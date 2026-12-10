using project.DataLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace project.DataLayer.Repositories.Abstract
{
    public interface IStudentRepository
    {
        bool Insert(Student student);

        bool Update(Student student);

        bool HardDelete(int id);

        bool SoftDelete(int id);

        Student? GetById(int id);

        List<Student> GetAll();
    }
}
