using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using MontVert.DossierPatient.Contracts;
using MontVert.IdentiteAcces.Contracts;

namespace MontVert.IntegrationTests;

public sealed class DossierPatientTests(MontVertApiFactory factory) : IClassFixture<MontVertApiFactory>
{
    private const string Base = "/api/dossier-patient/patients";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    // Le médecin a tous les droits sur le dossier patient : ces tests portent sur le métier, pas sur les droits.
    private readonly HttpClient _client = factory.ClientEnTantQue(Roles.Medecin);

    private sealed record PatientDetail(Guid Id, string Nom, string Prenom, DateOnly DateNaissance, List<AllergieDto> Allergies);

    private async Task<PatientResume> CreerPatient(string nom = "Martin", string prenom = "Claire")
    {
        var response = await _client.PostAsJsonAsync(Base, new { nom, prenom, dateNaissance = "1980-04-12" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<PatientResume>(Json))!;
    }

    [Fact]
    public async Task Creer_un_patient_puis_le_relire()
    {
        var cree = await CreerPatient("  Durand ", "Paul");

        var detail = await _client.GetFromJsonAsync<PatientDetail>($"{Base}/{cree.Id}", Json);

        Assert.NotNull(detail);
        Assert.Equal("Durand", detail.Nom); // espaces retirés
        Assert.Equal(new DateOnly(1980, 4, 12), detail.DateNaissance);
        Assert.Empty(detail.Allergies);
    }

    [Theory]
    [InlineData("", "Claire", "1980-01-01", "nom")]
    [InlineData("Martin", "  ", "1980-01-01", "prenom")]
    [InlineData("Martin", "Claire", "2999-01-01", "dateNaissance")]
    public async Task Creation_refusee_si_donnees_invalides(string nom, string prenom, string date, string champEnErreur)
    {
        var response = await _client.PostAsJsonAsync(Base, new { nom, prenom, dateNaissance = date });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var corps = await response.Content.ReadAsStringAsync();
        Assert.Contains(champEnErreur, corps);
    }

    [Fact]
    public async Task Patient_inconnu_renvoie_404()
    {
        var response = await _client.GetAsync($"{Base}/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Declarer_une_allergie_la_rend_visible_et_publie_l_evenement()
    {
        var patient = await CreerPatient();

        var response = await _client.PostAsJsonAsync($"{Base}/{patient.Id}/allergies",
            new { libelle = "Arachide", criticite = "Vitale" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var detail = await _client.GetFromJsonAsync<PatientDetail>($"{Base}/{patient.Id}", Json);
        var allergie = Assert.Single(detail!.Allergies);
        Assert.Equal("Arachide", allergie.Libelle);
        Assert.Equal(CriticiteAllergie.Vitale, allergie.Criticite);

        // RM1 : la cuisine doit être prévenue -> l'événement est bien publié.
        var evenement = Assert.Single(factory.AllergiesDeclarees.Recus, e => e.PatientId == patient.Id);
        Assert.Equal(CriticiteAllergie.Vitale, evenement.Criticite);
    }

    [Fact]
    public async Task Meme_allergie_deux_fois_renvoie_409_meme_avec_casse_differente()
    {
        var patient = await CreerPatient();
        await _client.PostAsJsonAsync($"{Base}/{patient.Id}/allergies", new { libelle = "Pénicilline", criticite = "Elevee" });

        var doublon = await _client.PostAsJsonAsync($"{Base}/{patient.Id}/allergies",
            new { libelle = "  PÉNICILLINE ", criticite = "Faible" });

        Assert.Equal(HttpStatusCode.Conflict, doublon.StatusCode);
    }

    [Fact]
    public async Task Allergies_triees_de_la_plus_grave_a_la_moins_grave()
    {
        var patient = await CreerPatient();
        foreach (var (libelle, criticite) in new[] { ("Lactose", "Faible"), ("Arachide", "Vitale"), ("Iode", "Elevee") })
        {
            await _client.PostAsJsonAsync($"{Base}/{patient.Id}/allergies", new { libelle, criticite });
        }

        var detail = await _client.GetFromJsonAsync<PatientDetail>($"{Base}/{patient.Id}", Json);

        Assert.Equal(["Arachide", "Iode", "Lactose"], detail!.Allergies.Select(a => a.Libelle));
    }

    [Fact]
    public async Task Allergie_sans_criticite_valide_est_refusee()
    {
        var patient = await CreerPatient();

        var response = await _client.PostAsJsonAsync($"{Base}/{patient.Id}/allergies", new { libelle = "Latex" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Allergie_sur_patient_inconnu_renvoie_404()
    {
        var response = await _client.PostAsJsonAsync($"{Base}/{Guid.NewGuid()}/allergies",
            new { libelle = "Latex", criticite = "Elevee" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Recherche_par_nom_insensible_a_la_casse()
    {
        await CreerPatient("Lefebvre", "Anne");

        var resultats = await _client.GetFromJsonAsync<List<PatientResume>>($"{Base}?recherche=lefeb", Json);

        Assert.Contains(resultats!, p => p.Nom == "Lefebvre");
    }
}
