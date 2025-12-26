using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace API.Controllers;

// NOTE: Primary Constructor: we define the dependencies of the controller here in the class definition.
// Because we added AppDbContext as a Service, it will be injected automatically here and disposed of when no longer needed.
// NOTE 2: Primary constructors can be used when we have a single constructor to reduce boilerplate code.
public class ActivitiesController(AppDbContext context) : BaseApiController
{
    // HTTP endpoints
    [HttpGet]
    public async Task<ActionResult<List<Activity>>> GetActivities()
    {
        return await context.Activities.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Activity>> GetActivity(string id)
    {
        var activity = await context.Activities.FindAsync(id);
        return activity != null ? Ok(activity) : NotFound();
    }
}
