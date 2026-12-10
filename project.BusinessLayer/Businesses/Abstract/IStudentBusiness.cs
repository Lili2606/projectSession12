using project.BusinessLayer.Dtos;
using project.DataLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace project.BusinessLayer.Businesses.Abstract
{
    public interface IStudentBusiness
    {
        bool Register(RegisterDto dto);

        bool RegisterByAdmin(RegisterStudentByAdminDto dto);

        bool Update(UpdateStudentDto dto);

        bool HardDelete(int id);

        bool SoftDelete(int id);

        Student? GetById(int id);

        List<Student> GetStudents();

        List<Student> LoadStudentMockData();
    }
}
