using DomianLayer.Contracts;
using ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Service
{
    public class CasheService(ICashRepository _cashRepository) : ICasheService
    {
        public async Task<string?> GetAsync(string key)
       =>await _cashRepository.GetAsync(key);
        

        public async Task SetAsync(string CasheKey, object CasheValue, TimeSpan TimeToLive)
        {
           var value= JsonSerializer.Serialize(CasheValue);
              await _cashRepository.SetAsync(CasheKey, value, TimeToLive);
        }
    }
}
