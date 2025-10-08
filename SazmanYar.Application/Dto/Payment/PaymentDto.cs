using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Dto.Payment
{
    public class PaymentDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public long Price { get; set; }
        public DateTime DateTime { get; set; }
        public long BudgetAssignmentId { get; set; }
        public long PaymentMethodId { get; set; }
       
    }
}
