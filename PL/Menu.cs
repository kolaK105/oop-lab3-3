using System;
using System.Collections.Generic;
using BLL;
using DAL;

namespace PL
{
    public class Menu
    {
        private readonly EntityService _service;

        public Menu(EntityService service)
        {
            _service = service;
        }

        public void MainMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- МЕНЮ (Лабораторна 3.3, Варіант 7) ---");
                Console.WriteLine("1. Показати всіх студентів");
                Console.WriteLine("2. Додати студента");
                Console.WriteLine("3. Видалити студента за квитком");
                Console.WriteLine("4. Студенти з ідеальною вагою (Ріст - 110 = Вага)");
                Console.WriteLine("0. Вихід");
                Console.Write("Вибір: ");
                string choice = Console.ReadLine() ?? "";

                try
                {
                    switch (choice)
                    {
                        case "1":
                            List<Student> all = _service.GetAllStudents();
                            Console.WriteLine($"Усього записів: {all.Count}");
                            foreach (var s in all)
                                Console.WriteLine($"{s.LastName} {s.FirstName}, Ріст: {s.Height}, Вага: {s.Weight}, Квиток: {s.StudentId}, Паспорт: {s.Passport}");
                            break;
                        case "2":
                            Student st = new Student();
                            Console.Write("Прізвище: "); st.LastName = Console.ReadLine() ?? "";
                            Console.Write("Ім'я: "); st.FirstName = Console.ReadLine() ?? "";
                            Console.Write("Ріст (см): "); int.TryParse(Console.ReadLine(), out int h); st.Height = h;
                            Console.Write("Вага (кг): "); double.TryParse(Console.ReadLine(), out double w); st.Weight = w;
                            Console.Write("Студентський квиток: "); st.StudentId = Console.ReadLine() ?? "";
                            Console.Write("Паспорт: "); st.Passport = Console.ReadLine() ?? "";
                            _service.AddStudent(st);
                            Console.WriteLine("Студента збережено у JSON.");
                            break;
                        case "3":
                            Console.Write("Введіть номер студентського квитка: ");
                            string id = Console.ReadLine() ?? "";
                            _service.RemoveByStudentId(id);
                            Console.WriteLine("Запис видалено.");
                            break;
                        case "4":
                            List<Student> ideal = _service.GetStudentsWithIdealWeight();
                            Console.WriteLine($"Кількість студентів з ідеальною вагою: {ideal.Count}");
                            foreach (var s in ideal)
                                Console.WriteLine($"{s.LastName} {s.FirstName} (Ріст: {s.Height}, Вага: {s.Weight})");
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Невірний пункт меню.");
                            break;
                    }
                }
                catch (StudentDomainException ex)
                {
                    Console.WriteLine($"Помилка бізнес-логіки: {ex.Message}");
                }
            }
        }
    }
}