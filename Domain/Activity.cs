using System;

namespace Domain;

public class Activity
{
    // An auto-implemented property has a getter and a setter
    // Note: keep it public to use the Entity Framework functionalities
    // Note 2: it's easier to work with strings as globally unique identifiers instead of using the actual GUID data type
    // Note 3: we initialize the Id property with a new GUID value converted to string
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public required string Title { get; set; }

    public DateTime Date { get; set; }

    public required string Description { get; set; }

    public required string Category { get; set; }

    public bool IsCancelled { get; set; }

    // location properties
    public required string City { get; set; }
    public required string Venue { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
