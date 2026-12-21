using System.Net;
using System.Net.Http.Json;
using PumpCare.Dto;

namespace PumpCare.Web.Servisi
{
    public class PumpCareKlijent
    {
        private readonly HttpClient _http;

        public PumpCareKlijent(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<PrijavaDto>> DajPrijaveAsync(int? statusId = null)
        {
            string url = "api/prijave";
            if (statusId.HasValue)
                url += "?statusId=" + statusId.Value;

            List<PrijavaDto>? lista = await _http.GetFromJsonAsync<List<PrijavaDto>>(url);
            return lista ?? new List<PrijavaDto>();
        }

        public async Task<PrijavaDto?> DajPrijavuAsync(int id)
        {
            HttpResponseMessage odgovor = await _http.GetAsync("api/prijave/" + id);
            if (odgovor.StatusCode == HttpStatusCode.NotFound)
                return null;

            odgovor.EnsureSuccessStatusCode();
            return await odgovor.Content.ReadFromJsonAsync<PrijavaDto>();
        }

        public async Task<KorisnikDto?> PrijaviKorisnikaAsync(PrijavaKorisnikaDto dto)
        {
            HttpResponseMessage odgovor = await _http.PostAsJsonAsync("api/korisnici/prijava", dto);
            if (odgovor.StatusCode == HttpStatusCode.Unauthorized)
                return null;

            odgovor.EnsureSuccessStatusCode();
            return await odgovor.Content.ReadFromJsonAsync<KorisnikDto>();
        }
    }
}