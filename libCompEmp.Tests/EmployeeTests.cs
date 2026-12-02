using System;
using System.Collections.Generic;
using System.Linq;
using libCompEmp;
using Xunit;

namespace libCompEmp.Tests;

public class EmployeeTests
{
    private (ApplicationContext context, Repository repo, CEFactory factory) Setup()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        return (context, repo, factory);
    }

    // 1. Добавление сотрудника без фабрики
    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var company = new Company("Test", 1);

        var result = repo.AddEmployee("Ivan", company);
        Assert.Null(result);
    }

    // 2. Добавление сотрудника по объекту компании
    [Fact]
    public void AddEmployee_ByCompanyObject_CreatesEmployee()
    {
        var (_, repo, _) = Setup();
        var company = repo.AddCompany("Test");

        var emp = repo.AddEmployee("Ivan", company!);
        Assert.NotNull(emp);
        Assert.Equal(1, emp.Id);
        Assert.Equal("Ivan", emp.Name);
    }

    // 3. Добавление сотрудника по ID компании
    [Fact]
    public void AddEmployee_ByCompanyId_CreatesEmployee()
    {
        var (_, repo, _) = Setup();
        var company = repo.AddCompany("Test");

        var emp = repo.AddEmployee("Petr", company!.Id);
        Assert.NotNull(emp);
        Assert.Equal(1, emp.Id);
    }

    // 4. Добавление нескольких сотрудников
    [Fact]
    public void AddEmployees_AddsMultiple()
    {
        var (_, repo, _) = Setup();
        var company = repo.AddCompany("Test");
        var list = new List<Employee>
        {
            new Employee("A", 0, company!),
            new Employee("B", 0, company!)
        };

        var count = repo.AddEmployees(list, company!);
        Assert.Equal(2, count);
        Assert.Equal(2, company!.Employees.Count);
    }

    // 5. Получение всех сотрудников компании
    [Fact]
    public void GetEmployees_ReturnsAll()
    {
        var (_, repo, _) = Setup();
        var company = repo.AddCompany("Test");
        repo.AddEmployee("A", company!);
        repo.AddEmployee("B", company!);

        var result = repo.GetEmployees(company!);
        Assert.Equal(2, result.Count());
    }

    // 6. Получение сотрудника по ID
    [Fact]
    public void GetEmployee_ById_ReturnsCorrect()
    {
        var (_, repo, _) = Setup();
        var company = repo.AddCompany("Test");
        var emp = repo.AddEmployee("A", company!);

        var result = repo.GetEmployee(emp!.Id, company!.Id);
        Assert.NotNull(result);
        Assert.Equal("A", result.Name);
    }

    // 7. Получение сотрудника по некорректным ID
    [Fact]
    public void GetEmployee_ByInvalidIds_ReturnsNull()
    {
        var (_, repo, _) = Setup();
        var company = repo.AddCompany("Test");
        repo.AddEmployee("A", company!);

        Assert.Null(repo.GetEmployee(999, company!.Id)); // Неверный ID сотрудника
        Assert.Null(repo.GetEmployee(1, 999)); // Неверный ID компании
    }

    // 8. Обновление сотрудника
    [Fact]
    public void UpdateEmployee_ChangesName()
    {
        var (_, repo, _) = Setup();
        var company = repo.AddCompany("Test");
        var emp = repo.AddEmployee("Old", company!);

        var updated = new Employee("New", emp!.Id, company!);
        var result = repo.UpdateEmployee(updated, company!);

        Assert.NotNull(result);
        Assert.Equal("New", result.Name);
    }

    // 9. Удаление сотрудника
    [Fact]
    public void RemoveEmployee_DeletesFromCompany()
    {
        var (_, repo, _) = Setup();
        var company = repo.AddCompany("Test");
        var emp = repo.AddEmployee("ToDelete", company!);

        repo.RemoveEmployee(emp!, company!);

        Assert.Empty(company!.Employees);
    }
}