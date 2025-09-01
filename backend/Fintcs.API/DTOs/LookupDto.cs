
namespace Fintcs.API.DTOs;

public class LookupDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? Value { get; set; } // For Year entity
}
