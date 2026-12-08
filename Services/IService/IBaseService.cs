using Models.DataAccess;
using Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace Services.IService
{
    public interface IBaseService
    {
        Task<IEnumerable<BaseClass>> GetAll(CancellationToken cancellationToken);
        Task CreateBase(BaseClassDTO baseClass, CancellationToken cancellationToken);
    }
}
