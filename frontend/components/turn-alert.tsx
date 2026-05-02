type Props = {
  playerName: string
  isMyTurn: boolean
}

export function TurnAlert({ playerName, isMyTurn }: Props) {
  return (
    <div className="fixed right-8 bottom-8 rounded-md border p-4 shadow-md">
      <p>{isMyTurn ? "Your turn!" : `It is ${playerName}'s turn!`}</p>
    </div>
  )
}
