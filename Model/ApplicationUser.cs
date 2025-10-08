using Batch2ApiTest.ViewModel;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Batch2ApiTest.Models
{
    public class ApplicationUser:IdentityUser
    {

        [Required]
        [RegularExpression(@"[a-zA-Z-_ ]+$", ErrorMessage = "Invalid Name")]
        [Column(TypeName = "NVARCHAR(40)")]
        public string FullName { get; set; }
        [Column(TypeName = "VARCHAR(500)")]
        public string? Address { get; set; }
     
    }
}
