using System;
using System.Collections.Generic;
using System.Text;

namespace project.DataLayer.Repositories.Abstract
{
    /// قرارداد خواندن اطلاعات ورود کاربران.
    public interface ILoginRepository
    {
        Dictionary<string, string> GetLogins();
    }
}
