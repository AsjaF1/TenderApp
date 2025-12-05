using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TenderApp.Utils;

public class FakePasswordPolicy : IPasswordPolicy
{
    public bool IsPasswordStrong(string password, string username)
    {
        return true; // sve se računa kao "dobro"
    }
}
