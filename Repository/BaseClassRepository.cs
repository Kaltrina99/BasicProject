using Microsoft.Extensions.Options;
using Models;
using Models.DataAccess;
using Models.DTO;
using Repositories.IRepository;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace Repositories
{
    public class BaseClassRepository : IBaseClassRepository
    {
        private readonly BaseRepository baseRepo;
        public BaseClassRepository(IOptions<DatabaseSettings> dbOptions)
        {
            DatabaseSettings dbSettings = dbOptions.Value;
            baseRepo = new BaseRepository(dbSettings.DefaultConnection);
        }
        public async Task CreateBase(BaseClassDTO baseClass, CancellationToken cancellationToken)
        {
            using (var con = await baseRepo.GetConnectionAsync(cancellationToken))
            {
                using (var cmd = new SqlCommand("dbo.CreateBase", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@name", SqlDbType.NVarChar, 50).Value = baseClass.Name;
                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                }
            }
        }

        public async Task<List<BaseClass>> GetAll(CancellationToken cancellationToken)
        {
            using (var con = await baseRepo.GetConnectionAsync(cancellationToken))
            using (var cmd = new SqlCommand("dbo.GetAll", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                {
                    var items = new List<BaseClass>();
                    while (await reader.ReadAsync(cancellationToken))
                    {
                        items.Add(new BaseClass
                        {
                            ID = reader.GetInt32(reader.GetOrdinal("ID")),
                            Name = reader.GetString(reader.GetOrdinal("Name")),
                            Active = reader.GetBoolean(reader.GetOrdinal("Active"))
                        });
                    }

                    return items;
                }
            }
        }
    }
}
