using SazmanYar.Shared.Abstraction.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Exception.Setting.Request
{
    internal class RequestTypeNullException : SettingExceptions
    {
        public RequestTypeNullException() : base("Request is empty !")
        {
        }
    }
}
