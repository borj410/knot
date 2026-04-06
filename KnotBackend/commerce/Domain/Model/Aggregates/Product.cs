namespace KnotBackend.commerce.Domain.Model.Aggregates;

using System;
using KnotBackend.commerce.Domain.Model.ValueObjects;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int SellerId { get; set; }
    public decimal CostPrice { get; set; }
    public decimal SalePrice { get; set; }
    public int Stock { get; set; }
    public Category Category { get; set; }
    public string Image { get; set; }
    public bool IsActive { get; set; }
    
    // pending: discount system

    private Product()
    {
        Name = string.Empty;
        Description = string.Empty;
        SellerId = 0;
        CostPrice = 0;
        SalePrice = 0;
        Image = string.Empty;
        IsActive = false;
    }

    public Product(string name, string description, int sellerid, decimal costprice, decimal saleprice, int stock, Category category, string image)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty.", nameof(name));
        if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description cannot be empty.", nameof(description));
        
        Name = name;
        Description = description;
        SellerId = sellerid;
        CostPrice = costprice;
        SalePrice = saleprice;
        Stock = stock;
        Category = category;
        Image = image;
        IsActive = true;
    }
    
    public void UpdateName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("Name cannot be empty.", nameof(newName));
        Name = newName;
    }
    
    public void UpdateDescription(string newDescription)
    {
        if (string.IsNullOrWhiteSpace(newDescription)) throw new ArgumentException("Description cannot be empty.", nameof(newDescription));
        Description = newDescription;
    }

    public void UpdateCostPrice(decimal costprice)
    {
        if (costprice <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(costprice), "Cost price can't be less than or equal to zero.");
        }
        CostPrice = costprice;
    }
    public void UpdateSalePrice(decimal saleprice)
    {
        if (saleprice <= 0) throw new ArgumentOutOfRangeException(nameof(saleprice));
        if (saleprice < CostPrice) 
        {
            throw new InvalidOperationException("Sale price cannot be lower than cost price.");
        }
        SalePrice = saleprice;
    }

    public void UpdateImage(string newImage)
    {
        Image = newImage;
    }
    
    public void AddStock(int quantity)
    {
        if (quantity < 0) 
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity to add to stock cannot be negative.");
        }
        Stock += quantity;
    }
    
    public void DecreaseStock(int quantity)
    {
        if (quantity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity to decrease cannot be negative.");
        }
        if (Stock < quantity)
        {
            throw new InvalidOperationException($"Insufficient stock. Available: {Stock}, Requested: {quantity}.");
        }
        Stock -= quantity;
    }
    
    public void SetStock(int newStock)
    {
        if (newStock < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(newStock), "Stock can't be negative.");
        }
        Stock = newStock;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Reactivate()
    {
        IsActive = true;
    }

    public void ForceDeactivate(int anonymizedSellerId)
    {
        if (anonymizedSellerId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(anonymizedSellerId), "Anonymized seller id must be greater than zero.");
        }

        Stock = 0;
        IsActive = false;
        SellerId = anonymizedSellerId;
    }
}