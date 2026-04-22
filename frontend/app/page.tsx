import { Button } from "@/components/retroui/Button"
import { redirect } from "next/navigation"

export default function Page() {
  async function getGame(_formData: FormData) {
    "use server"
    const res = await fetch("http://localhost:5022/games", {
      method: "POST",
    })

    if (!res.ok) {
      console.error(res.status)
      return
    }

    const data = await res.json()
    const id = data.id
    redirect(`/games/${id}`)
  }

  return (
    <form action={getGame}>
      <Button type="submit">Start a new game</Button>
    </form>
  )
}
