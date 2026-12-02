using System;
using System.Collections.Generic;
using System.Linq;

namespace libCompEmp;

public class Repository : IRepository
{
    private CEFactory? _factory;
    public ApplicationContext Context { get; }

    public Repository(ApplicationContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void FactoryRegistration(CEFactory factory)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    public Company? AddCompany(string companyName)
    {
        if (_factory == null) return null;
        return _factory.CreateCompany(companyName);
    }

    public int AddCompanies(List<Company> companiesList)
    {
        if (_factory == null || companiesList == null) return 0;
        int count = 0;
        foreach (var company in companiesList)
        {
            var newCompany = _factory.CreateCompany(company.Name);
            if (newCompany != null) count++;
        }
        return count;
    }

    public Company? UpdateCompany(Company company)
    {
        if (company == null) return null;
        var existing = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
        if (existing != null)
        {
            existing.Name = company.Name;
            return existing;
        }
        return null;
    }

    public void RemoveCompany(Company company)
    {
        if (company == null) return;
        Context.Companies.Remove(company);
    }

    public IEnumerable<Company> GetCompanies()
    {
        return Context.Companies;
    }

    public Company? GetCompany(int id)
    {
        return Context.Companies.FirstOrDefault(c => c.Id == id);
    }

    public Employee? AddEmployee(string employeeName, Company company)
    {
        if (_factory == null || company == null) return null;
        return _factory.CreateEmployee(employeeName, company);
    }

    public Employee? AddEmployee(string employeeName, int companyId)
    {
        if (_factory == null) return null;
        return _factory.CreateEmployee(employeeName, companyId);
    }

    public int AddEmployees(List<Employee> emplist, Company company)
    {
        if (_factory == null || emplist == null || company == null) return 0;
        int count = 0;
        foreach (var emp in emplist)
        {
            var newEmp = _factory.CreateEmployee(emp.Name, company);
            if (newEmp != null) count++;
        }
        return count;
    }

    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        if (employee == null || company == null) return null;
        var existing = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (existing != null)
        {
            existing.Name = employee.Name;
            return existing;
        }
        return null;
    }

    public void RemoveEmployee(Employee employee, Company company)
    {
        if (employee == null || company == null) return;
        company.Employees.Remove(employee);
    }

    public IEnumerable<Employee> GetEmployees(Company company)
    {
        if (company == null) return Enumerable.Empty<Employee>();
        return company.Employees;
    }

    public Employee? GetEmployee(int employeeId, int companyId)
    {
        var company = GetCompany(companyId);
        return company?.Employees.FirstOrDefault(e => e.Id == employeeId);
    }
}