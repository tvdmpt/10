using _8_практическая_работа.Models;

namespace _8_практическая_работа.Dto;

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<ProductSummaryDto> Products { get; set; } = new();
}

public class CreateCategoryDto
{
    public string Name { get; set; } = string.Empty;
}

public class UpdateCategoryDto
{
    public string Name { get; set; } = string.Empty;
}

public class PatchCategoryDto
{
    public string? Name { get; set; }
}

