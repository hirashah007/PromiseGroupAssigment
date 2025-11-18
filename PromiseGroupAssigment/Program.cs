using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PromiseGroupAssigment.Application.Services;
using PromiseGroupAssigment.Persistence;

public class Program
{
    public static async Task Main(string[] args)
    {
        string connStr = "Server=.;Database=PromiseGroup_db;Trusted_Connection=True;TrustServerCertificate=True";

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(connStr)
            .Options;

        using var db = new AppDbContext(options);

        try
        {
            // --- EF + LINQ ---
            var swEf = Stopwatch.StartNew();
            var treeEf = await CategoryService.BuildTreeEF(db);
            swEf.Stop();

            Console.WriteLine($"EF + LINQ Execution Time: {swEf.ElapsedMilliseconds} ms");

            // --- Stored Procedure ---
            var spService = new StoredProcedureService(connStr);

            var swSp = Stopwatch.StartNew();
            var treeSP = StoredProcedureService.GetTreeSP(connStr);
            swSp.Stop();

            Console.WriteLine($"Stored Procedure Execution Time: {swSp.ElapsedMilliseconds} ms");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error occurred: {ex.Message}");
        }

        Console.ReadLine();
    }
}
