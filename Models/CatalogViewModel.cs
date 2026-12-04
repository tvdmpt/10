namespace _8_практическая_работа.Models;

public class CatalogViewModel
{
    public IEnumerable<Product> Products { get; set; } = new List<Product>();
    public IEnumerable<Category> Categories { get; set; } = new List<Category>();
    public int? SelectedCategory { get; set; }
    public string SearchQuery { get; set; } = string.Empty;
    public string SortBy { get; set; } = "name_asc";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 6;
    public int TotalPages { get; set; }
    public int TotalItems { get; set; }
}
