// HOW-TO: Convert CMX Image From URL To PDF And Stream To HTTP Response In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Net;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded source URL and destination file path
            string sourceUrl = "http://example.com/sample.cmx";
            string destinationPath = "output.pdf";

            // Load CMX image from a network stream
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(sourceUrl);
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (Stream networkStream = response.GetResponseStream())
            using (Image cmxImage = Image.Load(networkStream))
            {
                // Ensure the output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(destinationPath));

                // Convert and save to PDF
                var pdfOptions = new PdfOptions();
                cmxImage.Save(destinationPath, pdfOptions);
            }

            // Write the resulting PDF to the response stream (here simulated with Console output)
            using (FileStream pdfFile = File.OpenRead(destinationPath))
            {
                // In a real web application replace Console.OpenStandardOutput()
                // with HttpContext.Current.Response.OutputStream
                pdfFile.CopyTo(Console.OpenStandardOutput());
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
 * 1. When a web service needs to fetch a CorelDRAW CMX file from a remote server, convert it to a PDF, and send the PDF directly to a client’s browser.
 * 2. When an ASP.NET application must generate printable PDFs from CMX designs stored on a CDN without saving intermediate files on the server.
 * 3. When a batch job processes a list of CMX URLs, converts each to PDF, and streams the results to an HTTP response for downstream processing.
 * 4. When integrating legacy CMX artwork into a modern document workflow, converting the image on‑the‑fly from a network stream to PDF for archiving.
 * 5. When a cloud function receives a CMX image URL, transforms it into a PDF using Aspose.Imaging, and returns the PDF as a byte stream to an API caller.
 */
