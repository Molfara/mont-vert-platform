import { useId } from 'react'

interface Props {
  label: string
  value: string
  onChange: (valeur: string) => void
  erreurs?: string[]
  type?: 'text' | 'date' | 'search'
  autoFocus?: boolean
  max?: string
}

/** Champ de formulaire accessible : label relié, message d'erreur annoncé aux lecteurs d'écran. */
export function ChampTexte({ label, value, onChange, erreurs, type = 'text', autoFocus, max }: Props) {
  const id = useId()
  const idErreur = `${id}-erreur`
  const enErreur = (erreurs?.length ?? 0) > 0

  return (
    <div className="champ">
      <label htmlFor={id}>{label}</label>
      <input
        id={id}
        type={type}
        value={value}
        max={max}
        autoFocus={autoFocus}
        onChange={(e) => onChange(e.target.value)}
        aria-invalid={enErreur}
        aria-describedby={enErreur ? idErreur : undefined}
      />
      {enErreur && (
        <p id={idErreur} className="champ-erreur">
          {erreurs!.join(' ')}
        </p>
      )}
    </div>
  )
}
