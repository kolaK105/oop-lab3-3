using System;
using System.Collections.Generic;
using DAL;

namespace BLL
{
    public class EntityService
    {
        private readonly EntityContext _context;

        public EntityService(EntityContext context)
        {
            _context = context;
        }

        public void AddStudent(Student student)
        {
            if (string.IsNullOrWhiteSpace(student.LastName) || string.IsNullOrWhiteSpace(student.FirstName))
                throw new StudentDomainException("Прізвище та ім'я студента не можуть бути порожніми.");
            if (student.Height < 100 || student.Height > 250)
                throw new StudentDomainException("Некоректне значення росту студента.");
            if (student.Weight < 30 || student.Weight > 250)
                throw new StudentDomainException("Некоректне значення ваги студента.");
            if (string.IsNullOrWhiteSpace(student.StudentId))
                throw new StudentDomainException("Номер студентського квитка обов'язковий.");

            List<Student> list = _context.LoadAll();
            list.Add(student);
            _context.SaveAll(list);
        }

        public List<Student> GetAllStudents()
        {
            return _context.LoadAll();
        }

        public bool RemoveByStudentId(string studentId)
        {
            List<Student> list = _context.LoadAll();
            int removed = list.RemoveAll(s => s.StudentId.Equals(studentId, StringComparison.OrdinalIgnoreCase));
            if (removed == 0)
                throw new StudentDomainException($"Студента з квитком {studentId} не знайдено.");

            _context.SaveAll(list);
            return true;
        }

        public List<Student> GetStudentsWithIdealWeight()
        {
            List<Student> list = _context.LoadAll();
            List<Student> ideal = new List<Student>();
            foreach (var st in list)
            {
                if (Math.Abs((st.Height - 110) - st.Weight) < 0.01)
                    ideal.Add(st);
            }
            return ideal;
        }
    }
}