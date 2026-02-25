using Microsoft.AspNetCore.Identity;

namespace EShop.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    // Navigation property for Orders
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
