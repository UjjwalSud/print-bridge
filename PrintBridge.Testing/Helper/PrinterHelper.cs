using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace PrintBridge.Testing.Helper
{
    public class ViewInstalledPrintersResponse
    {
        public required string PrinterName { get; set; }

    }
    public static class PrinterHelper
    {
        private static readonly HttpClient _httpClient = new()
        {
            BaseAddress = new Uri("http://localhost:1598/")
        };

        public static async Task<List<ViewInstalledPrintersResponse>> GetPrintersAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("printers");

                if (!response.IsSuccessStatusCode)
                    return new List<ViewInstalledPrintersResponse>();

                var json = await response.Content.ReadAsStringAsync();

                var printers = JsonSerializer.Deserialize<List<ViewInstalledPrintersResponse>>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                return printers ?? new List<ViewInstalledPrintersResponse>();
            }
            catch
            {
                return new List<ViewInstalledPrintersResponse>();
            }
        }

        public static async Task<bool> PrintPlainTextAsync(string printerName, string content)
        {
            try
            {
                var request = new
                {
                    PrinterName = printerName,
                    Content = content
                };

                var json = JsonSerializer.Serialize(request);

                var httpContent = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync("print/text", httpContent);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                // Optional logging
                Console.WriteLine($"Print error: {ex.Message}");
                return false;
            }
        }


        public static async Task<bool> PrintPdfAsync(string printerName, string documentTitle, string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    return false;

                // Convert PDF to Base64
                byte[] fileBytes = await File.ReadAllBytesAsync(filePath);
                string base64 = Convert.ToBase64String(fileBytes);

                var request = new
                {
                    PrinterName = printerName,
                    DocumentTitle = documentTitle,
                    Data = base64
                };

                var json = JsonSerializer.Serialize(request, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                var content = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync("print/pdf", content);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"PDF Print error: {ex.Message}");
                return false;
            }
        }

    }
}
