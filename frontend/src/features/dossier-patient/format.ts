/** "1980-04-12" -> "12/04/1980" (sans passer par Date, pour éviter tout décalage de fuseau horaire). */
export function dateFr(isoDate: string): string {
  const [annee, mois, jour] = isoDate.split('-')
  return `${jour}/${mois}/${annee}`
}

export function age(isoDate: string, aujourdhui = new Date()): number {
  const [annee, mois, jour] = isoDate.split('-').map(Number)
  let resultat = aujourdhui.getFullYear() - annee
  const anniversairePasse =
    aujourdhui.getMonth() + 1 > mois || (aujourdhui.getMonth() + 1 === mois && aujourdhui.getDate() >= jour)
  if (!anniversairePasse) resultat -= 1
  return resultat
}
