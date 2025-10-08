using SazmanYar.Shared.Abstraction.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Exception.Setting.Payment
{
    internal class PaymentMethodNullException : SettingExceptions
    {
        public PaymentMethodNullException() : base("Payment is null !")
        {
        }
    }
}
