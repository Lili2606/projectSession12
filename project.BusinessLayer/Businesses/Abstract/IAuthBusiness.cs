using project.BusinessLayer.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace project.BusinessLayer.Businesses.Abstract;

/// قرارداد منطق کسب و کار ورود به سیستم (احراز هویت).
public interface IAuthBusiness
{
    /// نتیجه ورود: موفق / نام کاربری یا رمزعبور اشتباه / عدم دسترسی به اطلاعات.
    LoginResultDto Login(string username, string password);
}