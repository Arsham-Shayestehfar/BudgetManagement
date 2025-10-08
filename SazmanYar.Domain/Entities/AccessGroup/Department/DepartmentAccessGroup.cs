using SazmanYar.Domain.Entities.Base;
using SazmanYar.Domain.Entities.Setting.Departments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Entities.AccessGroup.Department
{
    public class DepartmentAccessGroup:BaseEntity<long>
    {
        public long DepartmentId { get; set; }
        public Domain.Entities.Setting.Departments.Department Department { get; set; }


        public long AccessGroupId { get; set; }
        public Domain.Entities.AccessGroup.CreateGroup.AccessGroup AccessGroup { get; set; } 


        public bool Register { get; set; }
        public bool BudgetRequestRegister { get; set; } = false;
        public bool AssignmentRegister { get; set; } = false;
        public bool PaymentRegister { get; set; } = false;




        public bool Look { get; set; } = false;
        public bool BudgetRequestLook { get; set; } = false;
        public bool AssignmentLook{ get; set; } = false;
        public bool PaymentLook { get; set; } = false; 

   



        public bool Edit { get; set; }
        public bool BudgetRequestEdit { get; set; } = false;
        public bool AssignmentEdit { get; set; } = false;
        public bool PaymentEdit { get; set; } = false;



        public bool Delete { get; set; }
        public bool BudgetRequestDelete { get; set; } = false;
        public bool AssignmentDelete { get; set; } = false;
        public bool PaymentDelete { get; set; } = false;


    }
}
