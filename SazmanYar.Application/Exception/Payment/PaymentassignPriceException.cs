using SazmanYar.Shared.Abstraction.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Exception.Payment
{
    public class PaymentassignPriceException : SettingExceptions
    {
        public PaymentassignPriceException() : base("جمع مبلغ بیشتر از جمع مبلغ تخصیص یافته است")
        {
        }
    }
}
