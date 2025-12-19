using parserCbRf.Models;
using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace parserCbRf.Services
{
    public class ParserService : IParserService
    {
        private readonly HttpClient _httpClient;
        private const string CbrUrl = "https://www.cbr.ru/";
        private const string MetalsUrl = "https://www.cbr.ru/hd_base/metall/metall_base_new/";

        public ParserService()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        public async Task<List<CurrencyRate>> GetCurrencyRatesAsync()
        {
            return await GetCurrencyRatesFromXmlAsync();
        }

        public async Task<List<MetalRate>> GetMetalRatesAsync()
        {
            return await GetMetalRatesFromHtmlAsync();
        }

        private async Task<List<CurrencyRate>> GetCurrencyRatesFromXmlAsync()
        {
            try
            {
                var date = DateTime.Now.ToString("dd/MM/yyyy");
                var url = $"http://www.cbr.ru/scripts/XML_daily.asp?date_req={date}";

                var xml = await _httpClient.GetStringAsync(url);
                var doc = new HtmlAgilityPack.HtmlDocument();
                doc.LoadHtml(xml);

                var currencies = new List<CurrencyRate>();
                var targetCurrencies = new[] { "USD", "EUR", "CNY" };

                var valuteNodes = doc.DocumentNode.SelectNodes("//valute");
                if (valuteNodes == null)
                {
                    return currencies;
                }

                foreach (var valuteNode in valuteNodes)
                {
                    var charCode = valuteNode.SelectSingleNode("charcode")?.InnerText?.Trim();

                    if (targetCurrencies.Contains(charCode))
                    {
                        var name = valuteNode.SelectSingleNode("name")?.InnerText?.Trim();
                        var valueText = valuteNode.SelectSingleNode("value")?.InnerText?.Trim();
                        var nominal = valuteNode.SelectSingleNode("nominal")?.InnerText?.Trim();

                        if (decimal.TryParse(valueText?.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal rate))
                        {
                            currencies.Add(new CurrencyRate
                            {
                                Name = name,
                                Code = charCode,
                                Rate = rate,
                                Date = DateTime.Now,
                                Unit = $"за {nominal}"
                            });
                        }
                    }
                }

                return currencies;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Ошибка при получении курсов валют: {ex.Message}");
            }
        }

        private async Task<List<MetalRate>> GetMetalRatesFromHtmlAsync()
        {
            try
            {
                var html = await _httpClient.GetStringAsync(MetalsUrl);
                var doc = new HtmlAgilityPack.HtmlDocument();
                doc.LoadHtml(html);

                var metals = new List<MetalRate>();

                var allCells = doc.DocumentNode.SelectNodes("//td[@class='right']");

                if (allCells != null && allCells.Count >= 4)
                {
                    var rates = new[]
                    {
                new { Code = "Au", Name = "Золото" },
                new { Code = "Ag", Name = "Серебро" },
                new { Code = "Pt", Name = "Платина" },
                new { Code = "Pd", Name = "Палладий" }
            };

                    for (int i = 0; i < Math.Min(4, allCells.Count); i++)
                    {
                        var rateText = allCells[i].InnerText.Trim();
                        rateText = rateText.Replace(" ", "").Replace(",", ".");

                        if (decimal.TryParse(rateText, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal rate))
                        {
                            metals.Add(new MetalRate
                            {
                                Name = rates[i].Name,
                                Code = rates[i].Code,
                                RatePerGram = rate,
                                Date = DateTime.Now
                            });
                        }
                    }
                }

                if (metals.Count == 0)
                {
                    throw new ApplicationException("Не удалось извлечь данные о металлах");
                }

                return metals;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Ошибка при получении курсов металлов: {ex.Message}");
            }
        }
        private string GetMetalName(string code)
        {
            switch (code)
            {
                case "Au":
                    return "Золото";
                case "Ag":
                    return "Серебро";
                case "Pt":
                    return "Платина";
                case "Pd":
                    return "Палладий";
                default:
                    return code;
            }
        }

        private string GetMetalCode(string metalName)
        {
            string upperName = metalName.ToUpperInvariant();

            if (upperName.Contains("ЗОЛОТ") || upperName.Contains("AU") || upperName.Contains("GOLD"))
                return "Au";
            if (upperName.Contains("СЕРЕБР") || upperName.Contains("AG") || upperName.Contains("SILVER"))
                return "Ag";
            if (upperName.Contains("ПЛАТИН") || upperName.Contains("PT") || upperName.Contains("PLATINUM"))
                return "Pt";
            if (upperName.Contains("ПАЛЛАДИ") || upperName.Contains("PD") || upperName.Contains("PALLADIUM"))
                return "Pd";

            return "";
        }
    }
}