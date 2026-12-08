using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Models.DataAccess;
using Models.DTO;
using Services.IService;

namespace Services
{
    public class BaseService : IBaseService
    {
        private readonly HttpClient _httpClient;

        public BaseService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task CreateBase(BaseClassDTO baseClass, CancellationToken cancellationToken)
        {
            using (var response = await _httpClient.PostAsJsonAsync(
                "api/BaseClass/CreateBase",
                baseClass,
                cancellationToken))
            {
                response.EnsureSuccessStatusCode();
            }
        }

        public async Task<IEnumerable<BaseClass>> GetAll(CancellationToken cancellationToken)
        {
            using (var response = await _httpClient.GetAsync("api/BaseClass/GetAll", cancellationToken))
            {
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<BaseClass>>(cancellationToken: cancellationToken)
                    ?? throw new InvalidDataException("The API returned an empty response for the base-class list.");
            }
        }
    }
}
