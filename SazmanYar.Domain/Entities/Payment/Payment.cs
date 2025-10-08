using SazmanYar.Domain.Entities.Assignment.BudgetAssignmnet;
using SazmanYar.Domain.Entities.Base;
using SazmanYar.Domain.Entities.Setting.Payments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Entities.Payment
{
    public class Payment : BaseEntity<long>
    {
        public string  Title { get; set; }
        public long Price { get; set; }
        public DateTime DateTime { get; set; }


        public long  BudgetAssignmentId { get; set; }
        public BudgetAssignment BudgetAssignment { get; set; }


        public long PaymentMethodId { get; set; }
        public PaymentMethod PaymentMethod { get; set; }


        public Guid? SazmanUserId { get; set; }

        //public Guid? UserId { get; set; } 


        //public User.User? User { get; set; }
    }
}
