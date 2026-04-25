using System.ComponentModel.DataAnnotations;

namespace AppName.Infrastructure.Supabase;

public class SupabaseOptions
{
    public const string SectionName = "Supabase";

    [Required(ErrorMessage = "Supabase:Url is required")]
    [Url(ErrorMessage = "Supabase:Url must be a valid URL")]
    public string Url { get; set; } = string.Empty;

    [Required(ErrorMessage = "Supabase:AnonKey is required")]
    public string AnonKey { get; set; } = string.Empty;

    /// <summary>
    /// Optional override for Edge Function base URL (defaults to Supabase Url).
    /// Enables local function testing without changing the primary Supabase endpoint.
    /// </summary>
    public string? EdgeUrl { get; set; }
}
