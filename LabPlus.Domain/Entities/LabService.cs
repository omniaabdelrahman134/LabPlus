using LabPlus.Domain.Common;
using LabPlus.Domain.Enums;

namespace LabPlus.Domain.Entities;


// A test/service a lab offers (Kidney panel, Blood tests, X-ray...) with its price
public class LabService : BaseEntity
{
    public Guid LabId { get; set; }
    public Lab Lab { get; set; } = null!;

    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public string? PrepInstructions { get; set; }   // shown in "Before you go"
    public bool IsActive { get; set; } = true;
}
