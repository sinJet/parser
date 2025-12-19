using parserCbRf.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace parserCbRf.Services
{
    public interface IParserService
    {
        Task<List<CurrencyRate>> GetCurrencyRatesAsync();
        Task<List<MetalRate>> GetMetalRatesAsync();
    }
}