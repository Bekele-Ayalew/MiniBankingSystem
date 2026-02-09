using Microsoft.AspNetCore.Identity;

namespace MiniBankingSystem.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; }
}
