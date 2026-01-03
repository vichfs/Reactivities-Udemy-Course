// Define the Activity type
// Note: the difference between a type and an interface in TypeScript is mostly stylistic
// and since the convention for C# would be to use and `I` prefix for interfaces (e.g. IActivity), we use a type here
type Activity = {
  id: string
  title: string
  date: string
  description: string
  category: string
  isCancelled: boolean
  city: string
  venue: string
  latitude: number
  longitude: number
}
