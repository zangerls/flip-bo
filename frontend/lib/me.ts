import z from "zod"

const BASE_URL = process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5022"

const meSchema = z.object({
  userId: z.guid(),
  displayName: z.string(),
})
export type Me = z.infer<typeof meSchema>

export async function getMe(): Promise<Me> {
  const res = await fetch(`${BASE_URL}/me`, { credentials: "include" })
  if (!res.ok) throw new Error(`Failed to fetch /me: ${res.status}`)
  const data = await res.json()
  return meSchema.parse(data)
}

export async function setName(name: string): Promise<void> {
  const res = await fetch(`${BASE_URL}/me/name`, {
    method: "PUT",
    credentials: "include",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ name }),
  })
  if (!res.ok) throw new Error(`Failed to set name: ${res.status}`)
}
