using System;
using System.Linq;
using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly Repository _repo;

    public Menu(Repository repo, CEFactory factory)
    {
        _repo = repo;
    }

    public void Start()
    {
        while (true)
        {
            Console.Clear();

            ViewUtils.PrintSeparator();
            Console.WriteLine(" Менеджмент компаний и сотрудников");
            ViewUtils.PrintSeparator();
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистка всех данных");
            Console.WriteLine("5. Выход");

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1: CompanyMenu(); break;
                case 2: EmployeeMenu(); break;
                case 3: ViewData(); break;
                case 4: ClearAllData(); break;
                case 5: return;
                default: Console.WriteLine("Неверный выбор."); break;
            }

            if (choice != 5)
            {
                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }
    }

    private void CompanyMenu()
    {
        Console.Clear();
        ViewUtils.PrintHeader("Управление компаниями");
        Console.WriteLine("1. Добавить компанию");
        Console.WriteLine("2. Обновить компанию");
        Console.WriteLine("3. Удалить компанию");
        Console.WriteLine("0. Назад");

        int choice = ConsoleInput.ReadInt("Выберите пункт: ");

        switch (choice)
        {
            case 1:
                string name = ConsoleInput.ReadString("Введите название компании: ");
                var company = _repo.AddCompany(name);
                Console.WriteLine(company != null ? $"Создана компания ID={company.Id}" : "Ошибка создания.");
                break;

            case 2:
                int idToUpdate = ConsoleInput.ReadInt("Введите ID компании для обновления: ");
                var compToUpdate = _repo.GetCompany(idToUpdate);
                if (compToUpdate != null)
                {
                    string newName = ConsoleInput.ReadString("Введите новое название: ");
                    var updatedComp = new Company(newName, compToUpdate.Id);
                    _repo.UpdateCompany(updatedComp);
                    Console.WriteLine("Компания обновлена.");
                }
                else Console.WriteLine("Компания не найдена.");
                break;

            case 3:
                int idToDel = ConsoleInput.ReadInt("Введите ID компании для удаления: ");
                var compToDel = _repo.GetCompany(idToDel);
                if (compToDel != null)
                {
                    _repo.RemoveCompany(compToDel);
                    Console.WriteLine("Компания удалена.");
                }
                else Console.WriteLine("Компания не найдена.");
                break;
        }
    }

    private void EmployeeMenu()
    {
        Console.Clear();
        ViewUtils.PrintHeader("Управление сотрудниками");
        Console.WriteLine("1. Добавить сотрудника");
        Console.WriteLine("2. Обновить сотрудника");
        Console.WriteLine("3. Удалить сотрудника");
        Console.WriteLine("0. Назад");

        int choice = ConsoleInput.ReadInt("Выберите пункт: ");

        switch (choice)
        {
            case 1:
                int compId = ConsoleInput.ReadInt("Введите ID компании: ");
                string name = ConsoleInput.ReadString("Введите имя сотрудника: ");
                var emp = _repo.AddEmployee(name, compId);
                if (emp != null) Console.WriteLine($"Сотрудник добавлен с ID={emp.Id}");
                else Console.WriteLine("Ошибка: компания не найдена.");
                break;

            case 2:
                int compIdUpd = ConsoleInput.ReadInt("Введите ID компании сотрудника: ");
                int empIdUpd = ConsoleInput.ReadInt("Введите ID сотрудника для обновления: ");

                var compUpd = _repo.GetCompany(compIdUpd);
                var empUpd = _repo.GetEmployee(empIdUpd, compIdUpd);

                if (compUpd != null && empUpd != null)
                {
                    string newName = ConsoleInput.ReadString("Введите новое имя сотрудника: ");
                    var updatedEmp = new Employee(newName, empUpd.Id, compUpd);
                    _repo.UpdateEmployee(updatedEmp, compUpd);
                    Console.WriteLine("Сотрудник обновлен.");
                }
                else Console.WriteLine("Сотрудник или компания не найдены.");
                break;

            case 3:
                int compIdDel = ConsoleInput.ReadInt("Введите ID компании сотрудника: ");
                int empIdDel = ConsoleInput.ReadInt("Введите ID сотрудника для удаления: ");

                var compDel = _repo.GetCompany(compIdDel);
                var empDel = _repo.GetEmployee(empIdDel, compIdDel);

                if (compDel != null && empDel != null)
                {
                    _repo.RemoveEmployee(empDel, compDel);
                    Console.WriteLine("Сотрудник удален.");
                }
                else Console.WriteLine("Сотрудник или компания не найдены.");
                break;
        }
    }

    private void ViewData()
    {
        Console.Clear();
        ViewUtils.PrintHeader("Просмотр данных");
        ViewUtils.PrintAllData(_repo.GetCompanies());
    }

    private void ClearAllData()
    {
        Console.Clear();
        ViewUtils.PrintHeader("Очистка всех данных");

        string confirm = ConsoleInput.ReadString("Вы уверены, что хотите удалить ВСЕ компании и сотрудников? (y/n): ");

        if (confirm.ToLower() == "y")
        {
            var allCompanies = _repo.GetCompanies().ToList();
            foreach (var comp in allCompanies)
            {
                _repo.RemoveCompany(comp);
            }
            Console.WriteLine("Все данные успешно удалены.");
        }
        else
        {
            Console.WriteLine("Очистка отменена.");
        }
    }
}