using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using NorthwindEfDesktop.Data.Generated;

namespace NorthwindEfDesktop.Services;

public sealed class NorthwindQueryService
{
    private readonly DbContextOptions<NorthwindGeneratedContext> _options;

    public NorthwindQueryService(string user, string password)
    {
        var connection = new MySqlConnectionStringBuilder
        {
            Server = "127.0.0.1", Port = 3306, Database = "northwind_ef_practice",
            UserID = user, Password = password
        };
        _options = new DbContextOptionsBuilder<NorthwindGeneratedContext>()
            .UseMySQL(connection.ConnectionString).Options;
    }

    public async Task<bool> CanConnectAsync()
    {
        await using var db = new NorthwindGeneratedContext(_options);
        return await db.Database.CanConnectAsync();
    }

    public async Task<List<string>> ExecuteAsync(int number)
    {
        await using var db = new NorthwindGeneratedContext(_options);
        switch (number)
        {
            case 3:
                var countries = await db.Customers.AsNoTracking().GroupBy(c => c.Country)
                    .Select(g => new { Country = g.Key, Count = g.Count() }).OrderBy(x => x.Country).ToListAsync();
                return countries.Select(x => $"{x.Country ?? "(не вказано)"}  |  клієнтів: {x.Count}").ToList();
            case 4:
                var cities = db.Customers.Select(c => c.City).Union(db.Employees.Select(e => e.City));
                var counts = await cities.Select(city => new {
                    City = city,
                    Customers = city == null ? 0 : db.Customers.Count(c => c.City == city),
                    Employees = city == null ? 0 : db.Employees.Count(e => e.City == city)
                }).OrderBy(x => x.City).ToListAsync();
                return counts.Select(x => $"{x.City ?? "(не вказано)"}  |  клієнтів: {x.Customers}  |  працівників: {x.Employees}").ToList();
            case 5:
                var shippers = await db.Shippers.AsNoTracking().Select(s => new {
                    s.CompanyName,
                    Total = s.Orders.Sum(o => o.Freight) ?? 0m
                }).OrderBy(x => x.CompanyName).ToListAsync();
                return shippers.Select(x => $"{x.CompanyName}  |  вартість: {Math.Round(x.Total, 0, MidpointRounding.AwayFromZero)}").ToList();
            case 6:
                var products = await db.Products.AsNoTracking().Select(p => new {
                    p.ProductName,
                    Category = db.Categories.Where(c => c.CategoryId == p.CategoryId).Select(c => c.CategoryName).FirstOrDefault()
                }).OrderBy(x => x.ProductName).ToListAsync();
                return products.Select(x => $"{x.ProductName}  |  {x.Category ?? "(без категорії)"}").ToList();
            default: throw new ArgumentOutOfRangeException(nameof(number));
        }
    }
}
