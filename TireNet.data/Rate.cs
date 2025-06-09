using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Globalization;

namespace TireNet.data
{
    public class Rate
    {
        public static async Task<double> GetRateUAH()
        {
            string url = "https://bank.gov.ua/NBUStatService/v1/statdirectory/exchange?valcode=USD&json";
            HttpClient client = new HttpClient();
            string json = await client.GetStringAsync(url);
            string pattern = @"""rate"":\s*([\d.]+)";
            Match match = Regex.Match(json, pattern);
            double rate;
            if (match.Success)
            {
                string stringRate = match.Groups[1].Value;
                rate = double.Parse(stringRate, CultureInfo.InvariantCulture);
            }
            else
            {
                rate = -404;
            }
            return rate;
        }
        public static async Task<double> GetRateEUR()
        {
            string url = "https://bank.gov.ua/NBUStatService/v1/statdirectory/exchange?valcode=EUR&json";
            HttpClient client = new HttpClient();
            string json = await client.GetStringAsync(url);
            string pattern = @"""rate"":\s*([\d.]+)";
            Match match = Regex.Match(json, pattern);
            double rate;
            if (match.Success)
            {
                string stringRate = match.Groups[1].Value;
                rate = double.Parse(stringRate, CultureInfo.InvariantCulture);
            }
            else
            {
                rate = -404;
            }
            return rate;
        }
    }
}
