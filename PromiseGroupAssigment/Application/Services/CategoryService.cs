using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PromiseGroupAssigment.Domain;
using PromiseGroupAssigment.Persistence;
using Microsoft.EntityFrameworkCore;


namespace PromiseGroupAssigment.Application.Services
{
    public class CategoryService
    {
        public static async Task<Category> BuildTreeEF(AppDbContext db)
        {
            var categories = await db.Categories.ToListAsync();
            var lookup = categories.ToLookup(c => c.ParentId);

            Category root = new Category { Name = "ROOT", Id = 0 };

            void BuildChildren(Category parent)
            {
                foreach (var child in lookup[parent.Id])
                {
                    parent.Children.Add(child);
                    BuildChildren(child);
                }
            }

            BuildChildren(root);
            return root;
        }

        public static void PrintTree(Category node, int level = 0)
        {
            if (node.Id != 0)
                Console.WriteLine($"{new string('-', level * 2)} {node.Name}");

            foreach (var child in node.Children)
                PrintTree(child, level + 1);
        }
    }






}

