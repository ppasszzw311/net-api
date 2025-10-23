using NET_API.Models.Nug;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NET_API.Dtos.Nug;

public class ProductResponseDto
{
    public int Id { get; set; }
    public string StoreId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal? Cost { get; set; } = null;
    public decimal? Price { get; set; } = null;
    public string Unit { get; set; } = string.Empty;
    public int? UnitCount { get; set; } = null;
    public string UseYn { get; set; } = "Y";
    public DateTime CreateAt { get; set; }
    public DateTime UpdateAt { get; set; }

    public ProductResponseDto(NugProduct product) 
    {
        Id = product.Id;
        StoreId = product.StoreId;
        Name = product.Name;
        Category = product.Category;
        Cost = product.Cost;
        Price = product.Price;
        Unit = product.Unit;
        UnitCount = product.UnitCount;
        UseYn = product.UseYn;
        CreateAt = product.CreateAt;
        UpdateAt = product.UpdateAt;
    }
}
