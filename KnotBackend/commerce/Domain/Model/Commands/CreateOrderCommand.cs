using KnotBackend.commerce.Domain.Model.ValueObjects; 
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Domain.Model.Commands
{
    public record CreateOrderCommand(
        [Required]
        int UserCustomerId,
        
        [Required]
        [EmailAddress]
        string UserEmail,
        
        [Required]
        [Phone]
        string UserPhone,
        
        [Required]
        string UserFullName,
        
        [Required]
        string RecipientName,
        
        [Required]
        OrderStatus Status,
        
        [Required]
        bool IsDelivery,
        
        Shipping? ShippingDetails 
    );
}