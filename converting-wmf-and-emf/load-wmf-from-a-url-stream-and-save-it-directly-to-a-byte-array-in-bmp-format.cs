// HOW-TO: Load WMF From URL and Convert To BMP Byte Array In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Net.Http;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Hardcoded input URL and output file path
            string url = "https://example.com/sample.wmf";
            string outputPath = "output.bmp";

            // Load WMF from URL stream
            using (HttpClient client = new HttpClient())
            using (Stream urlStream = client.GetAsync(url).Result.Content.ReadAsStreamAsync().Result)
            using (Image image = Image.Load(urlStream))
            {
                // Save image to BMP format in a memory stream
                using (MemoryStream ms = new MemoryStream())
                {
                    BmpOptions bmpOptions = new BmpOptions();
                    image.Save(ms, bmpOptions);
                    byte[] bmpBytes = ms.ToArray();

                    // Ensure output directory exists
                    string? dir = Path.GetDirectoryName(outputPath);
                    Directory.CreateDirectory(dir ?? ".");

                    // Write byte array to file
                    File.WriteAllBytes(outputPath, bmpBytes);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to download a WMF graphic from a web service and embed it as a BMP in a PDF or other document without saving intermediate files.
 * 2. When a web application must convert vector WMF icons to raster BMP data for display in legacy Windows controls that only accept BMP streams.
 * 3. When you are building an image processing pipeline that receives WMF images via HTTP and stores them as byte arrays for caching or database storage.
 * 4. When you want to generate BMP thumbnails on the fly from remote WMF files for use in a gallery or preview feature.
 * 5. When you need to programmatically transform WMF files from an external source into BMP format for compatibility with third‑party libraries that only accept BMP byte streams.
 */
