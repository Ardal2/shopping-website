using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace project_uni.Areas.Identity.Data;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{

    public string? Adderss { get; set; }
    public string? postcode { get; set; }
    public string? City  { get; set; }
    public string? state { get; set; }
    public string? Name { get; set; }
    public string? Lasst { get; set; }

}

