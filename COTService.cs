using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using System.Runtime.InteropServices;

namespace Soltec.ARBA
{
    [ComVisible(true)]
    public class COTService
    {
        private readonly HttpClient httpClient;
        public string baseUrl;
        public string user;
        public string password;

        public COTService()
        {
            // Nota: Para esta construcción manual, a veces es mejor NO usar CookieContainer 
            // automático si el servidor se confunde, pero lo dejamos por si ARBA devuelve cookies.
            var handler = new HttpClientHandler
            {
                UseCookies = true,
                CookieContainer = new CookieContainer()
            };

            httpClient = new HttpClient(handler)
            {
                Timeout = TimeSpan.FromSeconds(120)
            };
        }

        public COTResult EnviarRemito(string filePath)
        {
            var result = new COTResult();

            try
            {
                if (!File.Exists(filePath))
                {
                    result.Result = false;
                    result.Message = $"El archivo {filePath} no existe";
                    return result;
                }

                // --- CONSTRUCCIÓN MANUAL DEL MULTIPART ---
                string boundary = "---------------------------" + DateTime.Now.Ticks.ToString("x");
                string crlf = "\r\n";
                var encoding = Encoding.GetEncoding("ISO-8859-1");
                var bodyBytes = new List<byte>();

                // 1. Agregar Usuario
                string userHeader = $"--{boundary}{crlf}" +
                                    $"Content-Disposition: form-data; name=\"user\"{crlf}" +
                                    $"{crlf}" +
                                    $"{user}{crlf}";
                bodyBytes.AddRange(encoding.GetBytes(userHeader));

                // 2. Agregar Password
                string passHeader = $"--{boundary}{crlf}" +
                                    $"Content-Disposition: form-data; name=\"password\"{crlf}" +
                                    $"{crlf}" +
                                    $"{password}{crlf}";
                bodyBytes.AddRange(encoding.GetBytes(passHeader));

                // 3. Agregar Archivo
                string fileName = Path.GetFileName(filePath);
                string fileHeader = $"--{boundary}{crlf}" +
                                    $"Content-Disposition: form-data; name=\"file\"; filename=\"{fileName}\"{crlf}" +
                                    $"Content-Type: text/plain{crlf}" +
                                    $"{crlf}";
                bodyBytes.AddRange(encoding.GetBytes(fileHeader));

                byte[] fileData = File.ReadAllBytes(filePath);
                bodyBytes.AddRange(fileData);
                bodyBytes.AddRange(encoding.GetBytes(crlf));

                // 4. Footer final
                string footer = $"--{boundary}--{crlf}";
                bodyBytes.AddRange(encoding.GetBytes(footer));

                // --- PREPARAR LA REQUEST ---
                using (var content = new ByteArrayContent(bodyBytes.ToArray()))
                {
                    content.Headers.Remove("Content-Type");
                    content.Headers.TryAddWithoutValidation("Content-Type", "multipart/form-data; boundary=" + boundary);

                    // *** Bloqueo Síncrono de la llamada HTTP ***
                    // Usamos .GetAwaiter().GetResult() para llamar al método async de forma síncrona
                    // y bloquear la ejecución hasta que se complete la respuesta.
                    var response = httpClient.PostAsync(baseUrl, content).GetAwaiter().GetResult();

                    // *** Bloqueo Síncrono de la lectura de la respuesta ***
                    var responseBytes = response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();
                    var responseContent = encoding.GetString(responseBytes);

                    // Parsear respuesta directamente a COTResult
                    result = ArbaXmlParser.ParseToCOTResult(responseContent);

                    // Si hay error HTTP, sobreescribir el resultado
                    if (!response.IsSuccessStatusCode)
                    {
                        result.Result = false;
                        if (string.IsNullOrEmpty(result.Message))
                        {
                            result.Message = $"Error HTTP {(int)response.StatusCode}: {response.ReasonPhrase}";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.Result = false;
                result.Message = ex.Message;
            }

            return result;
        }
    }
}