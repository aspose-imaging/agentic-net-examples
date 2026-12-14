// HOW-TO: Convert ODG File to BMP Image with Original Size in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace OdgToBmpConverter
{
    class Program
    {
        static void Main()
        {
            string inputPath = "input.odg";
            string outputPath = "output/output.bmp";

            try
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    BmpOptions options = new BmpOptions();
                    image.Save(outputPath, options);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to display an OpenDocument graphic in a Windows application that only supports BMP format.
 * 2. When you must generate thumbnail previews of ODG drawings for a file explorer that uses BMP icons.
 * 3. When you are batch‑processing ODG diagrams to embed them into legacy reports that require BMP images.
 * 4. When you want to preserve the exact dimensions of an ODG illustration while converting it for printing on devices that accept BMP.
 * 5. When you need to convert user‑uploaded ODG files to BMP for storage in a database that stores raster images.
 */
