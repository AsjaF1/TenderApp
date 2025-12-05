using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenderApp.Utils
{
    public interface IPasswordPolicy
    {
        bool IsPasswordStrong(string password, string username);
    }
}
