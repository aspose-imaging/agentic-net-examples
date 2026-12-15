// HOW-TO: Convert CMX to JPEG with 90 Quality Using Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace ConvertCmxToJpeg
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.cmx";
                string outputPath = "output\\output.jpg";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    JpegOptions options = new JpegOptions();
                    options.Quality = 90;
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
 * 1. When a developer needs to display legacy CorelDRAW CMX artwork on a website, they can convert the CMX file to a JPEG with controlled quality.
 * 2. When an automated pipeline must generate thumbnail previews of CMX drawings for a digital asset management system, this code creates JPEGs at a specific compression level.
 * 3. When a desktop application imports CMX files and saves them as high‑quality JPEGs for printing or sharing, the JpegOptions quality setting ensures consistent output.
 * 4. When a batch job processes a folder of CMX files and stores the results in a separate directory, the code guarantees each image is saved as a JPEG with 90 % quality.
 * 5. When integrating Aspose.Imaging into a C# service that converts user‑uploaded CMX files to JPEG for email attachments, the example shows how to set the desired JPEG quality.
 */
