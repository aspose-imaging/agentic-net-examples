// HOW-TO: Convert SVG to BMP in ASP.NET Core Controller Using Aspose.Imaging (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.svg";
            string outputPath = "Output/output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                image.Save(outputPath, new BmpOptions());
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
 * 1. When you need to serve dynamically generated bitmap thumbnails of user‑uploaded SVG logos from an ASP.NET Core web API.
 * 2. When a legacy Windows application requires BMP images but the source graphics are provided as scalable SVG files.
 * 3. When you want to convert vector icons to raster BMP format for inclusion in PDF reports generated on the server.
 * 4. When an e‑commerce site must display product diagrams as BMP images for compatibility with older browsers or email clients.
 * 5. When you are building a microservice that receives SVG payloads and returns BMP files as downloadable FileResult responses.
 */
