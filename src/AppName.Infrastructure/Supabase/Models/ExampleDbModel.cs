using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace AppName.Infrastructure.Supabase.Models;

/// <summary>
/// Example DbModel — copy and rename for each Supabase table.
/// DbModels stay INSIDE Infrastructure only — never reference in Application or UI.
/// </summary>
[Table("examples")]
public class ExampleDbModel : BaseModel
{
    [PrimaryKey("id")]
    public string Id { get; set; } = string.Empty;

    [Column("user_id")]
    public string UserId { get; set; } = string.Empty;

    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    // Mapping: convert to Application DTO defined in Application/{Feature}/{Action}/{Name}Response.cs.
    // Example:
    //   public static ExampleResponse ToResponse(ExampleDbModel db) => new(
    //       Id: Guid.Parse(db.Id),
    //       UserId: Guid.Parse(db.UserId),
    //       Name: db.Name,
    //       CreatedAt: db.CreatedAt);
}
