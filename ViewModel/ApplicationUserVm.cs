using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Batch2ApiTest.ViewModel
{
    public class ApplicationUserVm
    {
        public string Id { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        [RegularExpression(@"[0-9]+$", ErrorMessage = "Mobile no should only numbers")]
        [StringLength(10, MinimumLength = 10)]
        public string? PhoneNumber { get; set; }
        public string? Password { get; set; }
        [Required]
        [RegularExpression(@"[a-zA-Z-_ ]+$", ErrorMessage = "Invalid Name")]
        public string FullName { get; set; }
        public string? Address { get; set; }
        public string? UserName { get; set; }

    }
}
