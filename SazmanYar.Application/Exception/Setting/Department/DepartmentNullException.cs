using SazmanYar.Shared.Abstraction.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Exception.Setting.Department
{
    internal class DepartmentNullException : SettingExceptions
    {
        public DepartmentNullException() : base("Department is null !")
        {
        }
    }
}
