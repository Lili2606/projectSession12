using Newtonsoft.Json;
using project.DataLayer.Models;
using project.DataLayer.Repositories.Abstract;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace project.DataLayer.Repositories.Concrete
{
    public sealed class StudentMockRepository : IStudentRepository
    {
        private const string ResourceName = "project.DataLayer.Data.MockData.students.json";

        private readonly List<Student> _students;
        private int _lastId;

        public StudentMockRepository()
        {
            _students = ReadMockData();

            int id = 0;
            foreach (Student student in _students)
            {
                student.Id = ++id;
            }

            _lastId = id;
        }

        public bool Insert(Student student)
        {
            student.Id = ++_lastId;
            _students.Add(student);
            return true;
        }

        public bool Update(Student student)
        {
            Student? current = _students.FirstOrDefault(x => x.Id == student.Id);
            if (current is null)
                return false;

            current.Name = student.Name;
            current.LastName = student.LastName;
            return true;
        }

        public bool HardDelete(int id)
        {
            return _students.RemoveAll(x => x.Id == id) > 0;
        }

        public bool SoftDelete(int id)
        {
            Student? current = _students.FirstOrDefault(x => x.Id == id);
            if (current is null)
                return false;

            current.IsDeleted = true;
            current.DeletedAt = DateTime.Now;
            return true;
        }

        public Student? GetById(int id)
        {
            return _students.FirstOrDefault(x => x.Id == id);
        }

        public List<Student> GetAll()
        {
            return _students.Where(x => !x.IsDeleted).ToList();
        }

        private static List<Student> ReadMockData()
        {
            Assembly assembly = typeof(StudentMockRepository).Assembly;

            using Stream? stream = assembly.GetManifestResourceStream(ResourceName)
                ?? throw new InvalidOperationException("فایل داده ماک یافت نشد.");

            using StreamReader reader = new StreamReader(stream);
            string json = reader.ReadToEnd();

            return JsonConvert.DeserializeObject<List<Student>>(json) ?? new List<Student>();
        }
    }
}
