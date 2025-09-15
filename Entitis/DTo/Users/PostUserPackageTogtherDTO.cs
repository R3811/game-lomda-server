using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitis.DTo.Users
{
    public class PostUserPackageTogtherDTO
    {
        public string ManagerPassword { get; set; } = null!;

        public string SubscriptionPrefix { get; set; } = null!;

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public bool? ReceiveEmails { get; set; }

        public string Phone { get; set; } = null!;

        //פרטי חבילה
        public int? UserId { get; set; }            
        public int PackageId { get; set; }
        public DateOnly StartDate { get; set; }
    }
}
