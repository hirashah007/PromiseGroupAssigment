using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using PromiseGroupAssigment.Domain;

namespace CategoryTreeApp.Infrastructure
{
    public class StoredProcedureService
    {
        private readonly string _connStr;

        public StoredProcedureService(string connStr)
        {
            _connStr = connStr ?? throw new ArgumentNullException(nameof(connStr));
        }

        public async Task<List<Category>> GetTreeAsync()
        {
            var list = new List<Category>();

            await using var conn = new SqlConnection(_connStr);
            await using var cmd = new SqlCommand("GetCategoryTree", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            await conn.OpenAsync();

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new Category
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    ParentId = reader.IsDBNull(reader.GetOrdinal("ParentId"))
                        ? (int?)null
                        : reader.GetInt32(reader.GetOrdinal("ParentId"))
                });
            }

            return list;
        }
    }
}
