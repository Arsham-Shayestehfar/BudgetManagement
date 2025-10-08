using SazmanYar.Domain.Entities.Assignment.ActionAssignment;
using SazmanYar.Domain.Entities.Base;
using SazmanYar.Domain.Entities.Request.BudgetAction;
using SazmanYar.Domain.Entities.Request.BudgetRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Entities.Assignment.BudgetAssignmnet
{
    public class BudgetAssignment : BaseEntity<long>
    {
        public string Title { get; set; }
       
        public long TotalCost { get; set; }
        public DateTime Date { get; set; }

       


        public List<string>? ActionTitle { get; set; } = new List<string>();

        public long BudgetRequestId { get; set; }
        public BudgetRequest BudgetRequest { get; set; }


        public Guid? SazmanUserId { get; set; }


        //public User.User? User { get; set; }


        public List<BudgetActionAssignment> BudgetActionAssignments { get; set; }
        public List<Payment.Payment> Payments { get; set; }


    }
}
