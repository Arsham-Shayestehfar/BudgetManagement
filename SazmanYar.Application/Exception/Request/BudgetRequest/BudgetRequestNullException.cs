using SazmanYar.Shared.Abstraction.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Exception.Request.BudgetRequest
{
    internal class BudgetRequestNullException : SettingExceptions
    {
        public BudgetRequestNullException() : base("Request is empty !")
        {
        }
    }
}
