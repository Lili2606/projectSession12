using project.DataLayer.DbContexts;
using project.DataLayer.Models;
using project.DataLayer.Repositories.Abstract;
using System;
using System.Collections.Generic;
using System.Text;

namespace project.DataLayer.Repositories.Concrete;

public class CodeFirst_StudentRepository : IStudentRepository
{
    public List<Student> GetAll()
    {
        using var db = new AppDbContext();
        List<Student> students = db.Students.ToList();
        return students;
    }

    public Student? GetById(int id)
    {
        using var db = new AppDbContext();
        Student? student = db.Students.FirstOrDefault(s => s.Id == id);
        return student;

    }

    public bool HardDelete(int id)
    {
        using var db = new AppDbContext();
        Student? student = db.Students.FirstOrDefault(s => s.Id == id);
        if (student is null)
            return false;

        db.Remove(student);
        var result = db.SaveChanges();
        return result > 0;
    }

    public bool Insert(Student student)
    {
        using var db = new AppDbContext();

        db.Students.Add(student);
        var result = db.SaveChanges();
        return result > 0;
    }

    public bool SoftDelete(int id)
    {
        using var db = new AppDbContext();
        Student? student = db.Students.FirstOrDefault(s => s.Id == id);
        if (student is null)
            return false;

        student.IsDeleted = true;
        var result = db.SaveChanges();
        return result > 0;
    }

    public bool Update(Student student)
    {
        using var db = new AppDbContext();
        Student? studentFromDb = db.Students.FirstOrDefault(s => s.Id == student.Id);
        if (student is null)
            return false;

        studentFromDb.Name = student.Name;
        studentFromDb.LastDocument = student.LastDocument;
        studentFromDb.MobileNumber = student.MobileNumber;
        studentFromDb.NationalCode = student.NationalCode;
        studentFromDb.LastName = student.LastName;
        var result = db.SaveChanges();
        return result > 0;
    }
}
