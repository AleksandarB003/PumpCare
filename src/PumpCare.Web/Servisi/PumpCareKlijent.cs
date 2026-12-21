using System.Net;
using System.Net.Http.Json;
using PumpCare.Dto;
using System.Text.Json;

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

        public async Task<List<NalogDto>> DajNalogeAsync(int? statusId = null)
        {
            string url = "api/nalozi";
            if (statusId.HasValue)
                url += "?statusId=" + statusId.Value;

            List<NalogDto>? lista = await _http.GetFromJsonAsync<List<NalogDto>>(url);
            return lista ?? new List<NalogDto>();
        }

        public async Task<NalogDto?> DajNalogAsync(int id)
        {
            HttpResponseMessage odgovor = await _http.GetAsync("api/nalozi/" + id);
            if (odgovor.StatusCode == HttpStatusCode.NotFound)
                return null;

            odgovor.EnsureSuccessStatusCode();
            return await odgovor.Content.ReadFromJsonAsync<NalogDto>();
        }

        public async Task<NalogDto?> DajNalogZaPrijavuAsync(int prijavaId)
        {
            HttpResponseMessage odgovor = await _http.GetAsync("api/nalozi/prijava/" + prijavaId);
            if (odgovor.StatusCode == HttpStatusCode.NotFound)
                return null;

            odgovor.EnsureSuccessStatusCode();
            return await odgovor.Content.ReadFromJsonAsync<NalogDto>();
        }

        public async Task<List<KorisnikDto>> DajTehnicareAsync()
        {
            List<KorisnikDto>? lista = await _http.GetFromJsonAsync<List<KorisnikDto>>("api/korisnici/tehnicari");
            return lista ?? new List<KorisnikDto>();
        }

        public async Task<List<LookupDto>> DajPrioritetiAsync()
        {
            List<LookupDto>? lista = await _http.GetFromJsonAsync<List<LookupDto>>("api/prioriteti");
            return lista ?? new List<LookupDto>();
        }

        public async Task<RezultatPoziva> KreirajNalogAsync(NalogNoviDto dto)
        {
            HttpResponseMessage odgovor = await _http.PostAsJsonAsync("api/nalozi", dto);

            if (odgovor.IsSuccessStatusCode)
            {
                JsonElement telo = await odgovor.Content.ReadFromJsonAsync<JsonElement>();
                return RezultatPoziva.Uspesno(telo.GetProperty("id").GetInt32());
            }

            if (odgovor.StatusCode == HttpStatusCode.BadRequest)
            {
                string tekst = await odgovor.Content.ReadAsStringAsync();
                try
                {
                    using JsonDocument dokument = JsonDocument.Parse(tekst);
                    if (dokument.RootElement.TryGetProperty("greska", out JsonElement greska))
                        return RezultatPoziva.Greska(greska.GetString() ?? "Nalog nije kreiran.");
                }
                catch (JsonException)
                {
                }
                return RezultatPoziva.Greska("Uneti podaci nisu ispravni.");
            }

            odgovor.EnsureSuccessStatusCode();
            return RezultatPoziva.Greska("Nalog nije kreiran.");
        }
    }
}