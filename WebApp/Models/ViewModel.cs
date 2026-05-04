namespace WebApp.Models;

/// <summary>
/// Provides a base class for all view models, containing a common identifier property for entity mapping and tracking.
/// </summary>
public abstract class ViewModel
{
    /// <summary>
    /// Gets or sets the unique identifier for the model. 
    /// This is nullable to accommodate "Create" scenarios where an ID has not yet been assigned by the database.
    /// </summary>
    public int? Id { get; set; }
}
