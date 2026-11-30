using DoctorPraca.OtherClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DoctorPraca.Services
{
    public class WlApiService
    {
        private static readonly HttpClient _client = new();

        public async Task<WlCompany?> SearchByNipAsync(string nip)
        {
            nip = new string(nip.Where(char.IsDigit).ToArray());

            if (nip.Length != 10)
                throw new ArgumentException("NIP musi zawierać 10 cyfr.");

            string date = DateTime.Today.ToString("yyyy-MM-dd");

            string url =
                $"https://wykazpodatnikowvat.mf.gov.pl/api/search/nip/{nip}?date={date}";

            var response = await _client.GetAsync(url);

            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Błąd API MF: {json}");
            }

            var result = JsonSerializer.Deserialize<WlApiResponse>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            return result?.Result?.Subject;
        }
    }

  
}
