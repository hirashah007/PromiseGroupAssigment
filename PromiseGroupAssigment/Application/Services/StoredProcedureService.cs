using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using PromiseGroupAssigment.Domain;

namespace PromiseGroupAssigment.Application.Services
{

    public class StoredProcedureService
    {
        private readonly string _connStr;

        public StoredProcedureService(string connStr)
        {
            _connStr = connStr;
        }

        public static List<Category> GetTreeSP(string connStr)
        {
            var list = new List<Category>();

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("GetCategoryTree", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Category
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            ParentId = reader.IsDBNull(2) ? null : reader.GetInt32(2)
                        });
                    }
                }
            }

            return list;


        }

        public void PrintTreeFromSP(List<Category> items)
        {
            void Print(int? parentId, int level)
            {
                foreach (var i in items.Where(x => x.ParentId == parentId))
                {
                    Console.WriteLine($"{new string('-', level * 2)} {i.Name}");
                    Print(i.Id, level + 1);
                }
            }

            Print(null, 0);
        }
    }
}
