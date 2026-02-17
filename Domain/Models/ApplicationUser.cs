using Microsoft.AspNetCore.Identity;

public class ApplicationUser: IdentityUser
{
    public string FullName{get; set;} = null!;
    public string Phone{get;set;}=null!;
    public UserRoles Role{get;set;}
    public List<Order> OrdersAsWaiter{get;set;}=new();

    public DateTime CreatedAtUtc{get; set;} = DateTime.UtcNow;
}