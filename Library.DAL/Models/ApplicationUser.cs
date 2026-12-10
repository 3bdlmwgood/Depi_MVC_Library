using Microsoft.AspNetCore.Identity;
using System.ClientModel.Primitives;
namespace Library.DAL.Models;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;
}