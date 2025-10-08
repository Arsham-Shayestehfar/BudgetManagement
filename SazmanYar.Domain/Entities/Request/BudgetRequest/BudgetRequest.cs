using SazmanYar.Domain.Entities.Assignment.BudgetAssignmnet;
using SazmanYar.Domain.Entities.Base;
using SazmanYar.Domain.Entities.Request.BudgetAction;
using SazmanYar.Domain.Entities.Setting.Credits;
using SazmanYar.Domain.Entities.Setting.Departments;
using SazmanYar.Domain.Entities.Setting.Requests;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Entities.Request.BudgetRequest
{
    public class BudgetRequest :BaseEntity<long>
    {
        public string  Title { get; set; }
  
        public string Year { get; set; }
        public DateTime DateTime { get; set; }


        public Department Department { get; set; }
        public RequestType RequestType { get; set; }
        public CreditPlace CreditPlace { get; set; }
        
        public Guid? SazmanUserId { get; set; }



      
        public long DepartmentId { get; set; }
        public long CreditPlaceId { get; set; } 
        public long RequestTypeId { get; set; }


        public List<SazmanYar.Domain.Entities.Request.BudgetAction.BudgetAction> BudgetActions { get; set; } = new();
        public List<BudgetAssignment> budgetAssignments { get; set; } = new();

        

    }
}
