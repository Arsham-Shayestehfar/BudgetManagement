using SazmanYar.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Entities.Setting.Payments
{
    public class PaymentMethod : BaseEntity<long>
    {
        public string Title { get; set; }

        public List<Payment.Payment> Payments { get; set; }
    }
}
