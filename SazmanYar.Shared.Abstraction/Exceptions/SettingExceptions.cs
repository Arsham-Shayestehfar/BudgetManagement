using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Shared.Abstraction.Exceptions
{
    public abstract class SettingExceptions : Exception
    {
        protected SettingExceptions(string message) : base(message) { } 
    }
}
