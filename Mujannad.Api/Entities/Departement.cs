using Mujannad.Api.Enums;

namespace Mujannad.Api.Entities;

public class Departement
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public DepartementType Type { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; } = false;
}
