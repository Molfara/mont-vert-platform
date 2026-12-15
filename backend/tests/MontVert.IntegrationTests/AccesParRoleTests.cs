using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using MontVert.DossierPatient.Contracts;
using MontVert.IdentiteAcces.Contracts;

namespace MontVert.IntegrationTests;

/// <summary>Vérifie la matrice d'accès validée (docs/securite/matrice-acces-par-role.md, section Dossier Patient).</summary>
public sealed class AccesParRoleTests(MontVertApiFactory factory) : IClassFixture<MontVertApiFactory>
{
    private const string Base = "/api/dossier-patient/patients";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    private sealed record PatientDetail(Guid Id, string Nom, List<AllergieDto> Allergies);

    private sealed record UtilisateurConnecte(string Identifiant, string Nom, List<string> Roles, string? Specialite, List<string> Permissions);

    private async Task<Guid> PatientAvecAllergie()
    {
        var medecin = factory.ClientEnTantQue(Roles.Medecin);
        var creation = await medecin.PostAsJsonAsync(Base, new { nom = "Testeur", prenom = "Alice", dateNaissance = "1975-06-01" });
        var patient = (await creation.Content.ReadFromJsonAsync<PatientResume>(Json))!;
        await medecin.PostAsJsonAsync($"{Base}/{patient.Id}/allergies", new { libelle = "Latex", criticite = "Elevee" });
        return patient.Id;
    }

    // --- Sans connexion : tout est refusé (401) ---

    [Fact]
    public async Task Sans_connexion_les_endpoints_du_dossier_renvoient_401()
    {
        var anonyme = factory.ClientEnTantQue();
        var id = Guid.NewGuid();

        Assert.Equal(HttpStatusCode.Unauthorized, (await anonyme.GetAsync(Base)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonyme.GetAsync($"{Base}/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await anonyme.PostAsJsonAsync(Base, new { nom = "X", prenom = "Y", dateNaissance = "1990-01-01" })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await anonyme.PostAsJsonAsync($"{Base}/{id}/allergies", new { libelle = "Latex", criticite = "Faible" })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonyme.GetAsync("/api/identite-acces/moi")).StatusCode);
    }

    // --- Lecture du dossier ---

    [Theory]
    [InlineData(Roles.Medecin)]
    [InlineData(Roles.Infirmier)]
    [InlineData(Roles.Accueil)]
    [InlineData(Roles.Dsi)]
    public async Task Roles_autorises_lisent_le_dossier_et_ses_allergies(string role)
    {
        var id = await PatientAvecAllergie();

        var detail = await factory.ClientEnTantQue(role).GetFromJsonAsync<PatientDetail>($"{Base}/{id}", Json);

        Assert.Equal("Latex", Assert.Single(detail!.Allergies).Libelle);
    }

    [Theory]
    [InlineData(Roles.Cuisine)]
    [InlineData(Roles.Entretien)]
    [InlineData(Roles.Rh)]
    [InlineData(Roles.ParcAuto)]
    [InlineData(Roles.Direction)]
    [InlineData(Roles.Dpo)]
    public async Task Autres_roles_ne_lisent_pas_le_dossier(string role)
    {
        var id = await PatientAvecAllergie();
        var client = factory.ClientEnTantQue(role);

        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync($"{Base}/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(Base)).StatusCode);
    }

    // --- Création de patient ---

    [Theory]
    [InlineData(Roles.Medecin, HttpStatusCode.Created)]
    [InlineData(Roles.Accueil, HttpStatusCode.Created)]
    [InlineData(Roles.Infirmier, HttpStatusCode.Forbidden)]
    [InlineData(Roles.Dsi, HttpStatusCode.Forbidden)]
    [InlineData(Roles.Cuisine, HttpStatusCode.Forbidden)]
    public async Task Creation_de_patient_selon_le_role(string role, HttpStatusCode attendu)
    {
        var response = await factory.ClientEnTantQue(role)
            .PostAsJsonAsync(Base, new { nom = "Nouveau", prenom = "Patient", dateNaissance = "1990-01-01" });

        Assert.Equal(attendu, response.StatusCode);
    }

    // --- Déclaration d'allergie ---

    [Theory]
    [InlineData(Roles.Medecin, HttpStatusCode.Created)]
    [InlineData(Roles.Infirmier, HttpStatusCode.Created)]
    [InlineData(Roles.Accueil, HttpStatusCode.Created)]
    [InlineData(Roles.Dsi, HttpStatusCode.Forbidden)]
    [InlineData(Roles.Cuisine, HttpStatusCode.Forbidden)]
    public async Task Declaration_d_allergie_selon_le_role(string role, HttpStatusCode attendu)
    {
        var id = await PatientAvecAllergie();

        var response = await factory.ClientEnTantQue(role)
            .PostAsJsonAsync($"{Base}/{id}/allergies", new { libelle = "Iode " + role, criticite = "Faible" });

        Assert.Equal(attendu, response.StatusCode);
    }

    [Fact]
    public async Task Refus_n_execute_pas_l_action()
    {
        var id = await PatientAvecAllergie();

        await factory.ClientEnTantQue(Roles.Dsi)
            .PostAsJsonAsync($"{Base}/{id}/allergies", new { libelle = "Pollen", criticite = "Faible" });

        var detail = await factory.ClientEnTantQue(Roles.Medecin).GetFromJsonAsync<PatientDetail>($"{Base}/{id}", Json);
        Assert.DoesNotContain(detail!.Allergies, a => a.Libelle == "Pollen");
    }

    // --- Utilisateur courant ---

    [Fact]
    public async Task Moi_renvoie_les_roles_et_les_permissions_derivees()
    {
        var moi = await factory.ClientEnTantQue(Roles.Infirmier)
            .GetFromJsonAsync<UtilisateurConnecte>("/api/identite-acces/moi", Json);

        Assert.Equal([Roles.Infirmier], moi!.Roles);
        Assert.Null(moi.Specialite);
        Assert.Equal(
            [Permissions.DossierPatient.DeclarerAllergie, Permissions.DossierPatient.LireAllergies, Permissions.DossierPatient.LirePatients],
            moi.Permissions);
    }

    [Theory]
    [InlineData(Specialites.Generaliste)]
    [InlineData(Specialites.Cardiologue)]
    [InlineData(Specialites.ChirurgienOrthopediste)]
    public async Task Moi_renvoie_la_specialite_du_medecin(string specialite)
    {
        var moi = await factory.ClientMedecin(specialite)
            .GetFromJsonAsync<UtilisateurConnecte>("/api/identite-acces/moi", Json);

        Assert.Equal(specialite, moi!.Specialite);
    }

    [Theory]
    [InlineData(Specialites.Generaliste)]
    [InlineData(Specialites.Cardiologue)]
    [InlineData(Specialites.ChirurgienOrthopediste)]
    public async Task Tout_medecin_declare_une_allergie_quelle_que_soit_sa_specialite(string specialite)
    {
        // Règle validée : les allergies sont des données médicales générales.
        var id = await PatientAvecAllergie();

        var response = await factory.ClientMedecin(specialite)
            .PostAsJsonAsync($"{Base}/{id}/allergies", new { libelle = "Iode " + specialite, criticite = "Faible" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Role_inconnu_n_a_aucune_permission()
    {
        var moi = await factory.ClientEnTantQue("visiteur")
            .GetFromJsonAsync<UtilisateurConnecte>("/api/identite-acces/moi", Json);

        Assert.Empty(moi!.Permissions);
    }

    [Theory]
    [InlineData("/patients", "/patients")]
    [InlineData("https://site-malveillant.example", "/")]
    [InlineData("//site-malveillant.example", "/")]
    [InlineData("/\\site-malveillant.example", "/")]
    public async Task Connexion_n_accepte_qu_un_retour_local(string retourDemande, string retourRetenu)
    {
        var client = factory.CreateClient(new() { AllowAutoRedirect = false });

        var response = await client.GetAsync($"/api/identite-acces/connexion?retour={Uri.EscapeDataString(retourDemande)}");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.StartsWith("https://idp.test/auth", response.Headers.Location!.ToString());
        Assert.Equal(retourRetenu, response.Headers.GetValues(MontVertApiFactory.EnTeteRetourOidc).Single());
    }
}
