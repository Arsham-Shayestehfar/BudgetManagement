using SazmanYar.Shared.Abstraction.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Exception.Setting.Credit
{
    internal class CreditPlaceNullException : SettingExceptions
    {
        public CreditPlaceNullException() : base("Credit Place is null ! ")
        {
        }
    }
}
