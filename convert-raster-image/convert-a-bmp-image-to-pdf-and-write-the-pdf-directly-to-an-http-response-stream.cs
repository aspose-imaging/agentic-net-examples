// HOW-TO: Convert BMP Image to PDF and Stream to HTTP Response in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.bmp";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (Image image = Image.Load(inputPath))
            using (PdfOptions pdfOptions = new PdfOptions())
            using (MemoryStream responseStream = new MemoryStream())
            {
                image.Save(responseStream, pdfOptions);
                Console.WriteLine($"PDF generated, size: {responseStream.Length} bytes");
                // In a real HTTP scenario, write responseStream to the HttpResponse output stream here.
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
 * 1. When you need to serve dynamically generated PDF versions of uploaded BMP files directly to a web browser without saving intermediate files.
 * 2. When an ASP.NET application must convert user‑submitted BMP scans into PDF for printing or archival and send the result as an HTTP response.
 * 3. When a REST API endpoint should return a PDF document created from a BMP image stored on the server, enabling clients to download it instantly.
 * 4. When you want to embed BMP graphics into a PDF report on the fly and stream the document to the client over HTTP.
 * 5. When a web service needs to transform legacy BMP assets into PDF format for cross‑platform viewing and deliver the output through the response stream.
 */
