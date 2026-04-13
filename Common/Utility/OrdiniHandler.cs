using Common.Utility.Models;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Common.Utility {
    public class OrdiniHandler {
        private enum OrdiniEndpoint {
            Test,
            Fornitori,
            Ordini,
            Articoli
        }

        private HttpClient SetupHttpClient(OrdiniEndpoint endpoint) {
            string url = $"{Properties.Settings.Default.APIOrdini}";

            switch (endpoint) {
                case OrdiniEndpoint.Test:
                    url += "/test";
                    break;
                case OrdiniEndpoint.Fornitori:
                    url += "/fornitori";
                    break;
                case OrdiniEndpoint.Ordini:
                    url += "/ordini/";
                    break;
                case OrdiniEndpoint.Articoli:
                    url += "/articoli/";
                    break;
            }

            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(url);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            return client;
        }

        public static async Task<bool> IsDBUp() {
            const int maxAttempts = 3;
            TimeSpan timeout = TimeSpan.FromSeconds(3);

            HttpClient client = new OrdiniHandler().SetupHttpClient(OrdiniEndpoint.Test);

            for (int attempt = 1; attempt <= maxAttempts; attempt++) {
                try {
                    using var cts = new CancellationTokenSource(timeout);
                    HttpResponseMessage response = await client.GetAsync("", cts.Token);

                    if (response.IsSuccessStatusCode) return true;
                } catch (OperationCanceledException) {
                    // timeout -> ritento
                    Debug.WriteLine($"Timeout n. {attempt}. Ritento.");
                } catch (HttpRequestException) {
                    // errore rete -> ritento
                    Debug.WriteLine($"Errore rete n. {attempt}. Ritento.");
                }

                await Task.Delay(500); // piccolo respiro
            }
            return false;
        }

        // ORDINI
        public async Task<int?> AddOrdine(Ordine ordine) {
            int? idOrdine = null;

            string parameters = $"?chiave_utente={await UserIdRegistryHandler.GetOrCreateUserId()}";
            var body = new StringContent(JsonSerializer.Serialize(ordine), Encoding.UTF8, "application/json");

            HttpClient client = SetupHttpClient(OrdiniEndpoint.Ordini);
            HttpResponseMessage response = await client.PostAsync(parameters, body);

            if (response.IsSuccessStatusCode) {
                // Estrapolo l'ID dell'ordine appena inserito e lo ritorno
                string responseJson = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<OrdineResponse>(responseJson);
                if (result != null) idOrdine = result.IDOrdine;
                Debug.WriteLine($"Ordine inserito: {idOrdine}");
            }

            return idOrdine;
        }

        public async Task<List<Ordine>> GetOrdini() {
            List<Ordine> ordini = [];

            string parameters = $"?chiave_utente={await UserIdRegistryHandler.GetOrCreateUserId()}";

            HttpClient client = SetupHttpClient(OrdiniEndpoint.Ordini);

            HttpResponseMessage response = await client.GetAsync(parameters).ConfigureAwait(false);

            if (response.IsSuccessStatusCode) {
                var jsonString = await response.Content.ReadAsStringAsync();
                var listaOrdini = JsonSerializer.Deserialize<List<Ordine>>(
                    JsonSerializer.Deserialize<JsonObject>(jsonString)?["Ordini"]    
                );

                if (listaOrdini != null) ordini.AddRange(listaOrdini);

                Debug.WriteLine(ordini[0].NomeCliente);
            }

            return ordini;
        }

        public async Task ChangeStatusOrdine(bool newStatusOrdine, int idOrdine) {
            string parameters = $"{idOrdine}?chiave_utente={await UserIdRegistryHandler.GetOrCreateUserId()}&status={newStatusOrdine.ToString().ToLower()}";

            HttpClient client = SetupHttpClient(OrdiniEndpoint.Ordini);
            HttpResponseMessage response = await client.PostAsync(parameters, null);

            Debug.WriteLine($"{new Uri(client.BaseAddress!, parameters)}");
            Debug.WriteLine($"{idOrdine}");

            if (response.IsSuccessStatusCode) {
                Debug.WriteLine("Stato ordine cambiato");
            } else { Debug.WriteLine($"ERRORE: {response.ReasonPhrase}"); }
        }

        // ARTICOLI
        public async Task AddArticoli(List<Articolo> articoli, int idOrdine) {
            string parameters = $"{idOrdine}?chiave_utente={await UserIdRegistryHandler.GetOrCreateUserId()}";

            HttpClient client = SetupHttpClient(OrdiniEndpoint.Articoli);

            Debug.WriteLine($"{client.BaseAddress}{parameters}");

            foreach (Articolo articolo in articoli) {
                var body = new StringContent(JsonSerializer.Serialize(articolo), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(parameters, body);

                if (response.IsSuccessStatusCode) Debug.WriteLine("Inserito articolo.");
            }
        }

        public async Task<List<Articolo>> GetOrdineArticoli(int idOrdine) {
            List<Articolo> articoli = [];

            string parameters = $"{idOrdine}?chiave_utente={await UserIdRegistryHandler.GetOrCreateUserId()}";

            HttpClient client = SetupHttpClient(OrdiniEndpoint.Articoli);

            HttpResponseMessage response = await client.GetAsync(parameters).ConfigureAwait(false);

            if (response.IsSuccessStatusCode) {
                var jsonString = await response.Content.ReadAsStringAsync();
                var listaArticoli = JsonSerializer.Deserialize<List<Articolo>>(
                    JsonSerializer.Deserialize<JsonObject>(jsonString)?["Articoli"]
                );

                if (listaArticoli != null) {
                    articoli.AddRange(listaArticoli);

                    Debug.WriteLine(articoli[0].NomeArticolo);
                }
            }

            return articoli;
        }

        // FORNITORI
        public async Task<int> AddFornitore(Fornitore fornitore) {
            int idFornitore = 0;

            var payload = new { Nome = fornitore.Nome, Url = fornitore.Url };

            string parameters = $"?chiave_utente={await UserIdRegistryHandler.GetOrCreateUserId()}";
            var body = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            Debug.WriteLine(JsonSerializer.Serialize(payload));

            HttpClient client = SetupHttpClient(OrdiniEndpoint.Fornitori);
            HttpResponseMessage response = await client.PostAsync(parameters, body);

            if (response.IsSuccessStatusCode) {
                // Estrapolo l'ID del fornitore appena inserito e lo ritorno
                string responseJson = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<FornitoreResponse>(responseJson);
                if (result != null) idFornitore = result.IDFornitore;
                Debug.WriteLine($"Fornitore inserito: {idFornitore}");
            }

            return idFornitore;
        }

        public async Task<List<Fornitore>> GetFornitori() {
            List<Fornitore> fornitori = [];

            string parameters = $"?chiave_utente={await UserIdRegistryHandler.GetOrCreateUserId()}";

            HttpClient client = SetupHttpClient(OrdiniEndpoint.Fornitori);

            HttpResponseMessage response = await client.GetAsync(parameters).ConfigureAwait(false);

            // Nell'else inserire gli altri codici di risposta (se non ci sono elementi, se l'utente non esiste...)
            if (response.IsSuccessStatusCode) {
                var jsonString = await response.Content.ReadAsStringAsync();
                var listaFornitori = JsonSerializer.Deserialize<List<Fornitore>>(
                    JsonSerializer.Deserialize<JsonObject>(jsonString)?["Fornitori"]
                );

                if (listaFornitori != null) {
                    fornitori.AddRange(listaFornitori);
                }
            }

            return fornitori;
        }
    }
}
