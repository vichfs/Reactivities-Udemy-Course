import { useEffect, useState } from "react"

function App() {
  // let's use a react component state to store our data
  // Note: activities stores our data and setActivities is the function we use to update it
  const [activities, setActivities] = useState<Activity[]>([])

  // another React hook is useEffect, which lets us run some code when the component loads
  // the array we specify is the list of dependencies
  // Note: when using useEffect in strict mode, it runs twice in development to help identify side effects
  // (test the cleanup function by returning it from useEffect, but we don't have one here)
  useEffect(() => {
    fetch('https://localhost:5001/api/activities')
      .then(response => response.json())
      .then(data => setActivities(data))
  }, [])

  return (
    <div>
      <h3 className="app" style={{color: "maroon"}}>Reactivities</h3>
      <ul>
        {activities.map(activity => (
          <li key={activity.id}>{activity.title}</li>
        ))}
      </ul>
    </div>
  )
}

export default App
