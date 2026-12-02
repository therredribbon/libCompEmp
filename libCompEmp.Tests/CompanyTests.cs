using System;
using System.Collections.Generic;
using System.Linq;
using libCompEmp;
using Xunit;

namespace libCompEmp.Tests;

public class CompanyTests
{
    private (ApplicationContext context, Repository repo, CEFactory factory) Setup()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        return (context, repo, factory);
    }

    // 1. Добавление компании без фабрики
    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);

        var result = repo.AddCompany("Test Company");
        Assert.Null(result);
    }

    // 2. Добавление компании с фабрикой
    [Fact]
    public void AddCompany_WithFactory_CreatesCompanyWithId1()
    {
        var (_, repo, _) = Setup();

        var result = repo.AddCompany("Test Company");
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Test Company", result.Name);
    }

    // 3. Добавление нескольких компаний
    [Fact]
    public void AddCompanies_AddsMultipleAndAssignsSequentialIds()
    {
        var (_, repo, _) = Setup();
        var list = new List<Company>
        {
            new Company("A", 0),
            new Company("B", 0)
        };

        var count = repo.AddCompanies(list);
        Assert.Equal(2, count);

        var companies = repo.GetCompanies().ToList();
        Assert.Equal(1, companies[0].Id);
        Assert.Equal(2, companies[1].Id);
    }

    // 4. Получение всех компаний
    [Fact]
    public void GetCompanies_ReturnsAllCompanies()
    {
        var (_, repo, _) = Setup();
        repo.AddCompany("A");
        repo.AddCompany("B");

        var result = repo.GetCompanies();
        Assert.Equal(2, result.Count());
    }

    // 5. Получение компании по ID
    [Fact]
    public void GetCompany_ById_ReturnsCorrectCompany()
    {
        var (_, repo, _) = Setup();
        var added = repo.AddCompany("A");

        var result = repo.GetCompany(added!.Id);
        Assert.NotNull(result);
        Assert.Equal("A", result.Name);
    }

    // 6. Получение компании по некорректному ID
    [Fact]
    public void GetCompany_ByInvalidId_ReturnsNull()
    {
        var (_, repo, _) = Setup();
        var result = repo.GetCompany(999);
        Assert.Null(result);
    }

    // 7. Обновление компании
    [Fact]
    public void UpdateCompany_ChangesName()
    {
        var (_, repo, _) = Setup();
        var company = repo.AddCompany("OldName");

        var updated = new Company("NewName", company!.Id);
        var result = repo.UpdateCompany(updated);

        Assert.NotNull(result);
        Assert.Equal("NewName", result.Name); // Убрали лишние ! здесь

        var compFromRepo = repo.GetCompany(company.Id);
        Assert.NotNull(compFromRepo);
        Assert.Equal("NewName", compFromRepo.Name);
    }

    // 8. Удаление компании
    [Fact]
    public void RemoveCompany_DeletesFromContext()
    {
        var (_, repo, _) = Setup();
        var company = repo.AddCompany("ToDelete");

        repo.RemoveCompany(company!);

        Assert.Null(repo.GetCompany(company!.Id));
        Assert.Empty(repo.GetCompanies());
    }
}