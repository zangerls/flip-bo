import { Button } from "./retroui/Button"
import { Dialog } from "./retroui/Dialog"

type Props = {
  winnerName: string | undefined
  opened: boolean
  onClose: () => void
}

export function WinnerDialog({ winnerName, opened, onClose }: Props) {
  return (
    <Dialog
      open={opened}
      onOpenChange={(open) => {
        if (!open) onClose()
      }}
    >
      <Dialog.Content aria-describedby={undefined}>
        <Dialog.Header>
          <h5>Congratulations!</h5>
        </Dialog.Header>
        <div className="p-4">
          <p>{`${winnerName} has won the game!`}</p>
          <Button onClick={onClose}>Close</Button>
        </div>
      </Dialog.Content>
    </Dialog>
  )
}
