type Props = {
  playerName: string
}

export function TurnAlert({ playerName }: Props) {
  return (
    <div className="absolute right-8 bottom-8 rounded-md border p-4 shadow-md">
      <p>{`It is ${playerName}'s turn!`}</p>
    </div>
  )
}
