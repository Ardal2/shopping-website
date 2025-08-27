using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace project_uni.Models
{
    public class User
    {
        internal object UserName;

        public int ID { get; set; }
        public int UserID { get; set; }
        
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public string Adderss { get; set;}
        public string postcode { get; set; }
        public bool sex { get; set; }

        public bool Ruls { get; set; }
       


    }
}
