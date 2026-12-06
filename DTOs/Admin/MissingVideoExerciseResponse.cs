using KryptonApi_EFCore.Models.Enums;

namespace KryptonApi_EFCore.DTOs.Admin;

public class MissingVideoExerciseResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public CategoryEnum Category { get; set; }

    public EquipmentEnum Equipment { get; set; }
}
