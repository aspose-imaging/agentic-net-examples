// HOW-TO: Convert OTG File to PNG Using MemoryStream In C# (Aspose.Imaging for .NET)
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

namespace MyApp
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.otg";
                string outputPath = "output\\output.png";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (FileStream fs = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
                using (MemoryStream ms = new MemoryStream())
                {
                    fs.CopyTo(ms);
                    ms.Position = 0;
                    using (Image image = Image.Load(ms))
                    {
                        PngOptions options = new PngOptions();
                        image.Save(outputPath, options);
                    }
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
 * 1. When a web service receives an OTG image as a byte array and must generate a PNG thumbnail for display.
 * 2. When a desktop application needs to read an OTG file from a network stream, convert it, and store the PNG result on disk.
 * 3. When batch processing a collection of OTG graphics held in memory to create PNG assets for a game engine.
 * 4. When integrating with a third‑party API that supplies OTG data via a stream and the application requires a PNG output for reporting.
 * 5. When performing on‑the‑fly format conversion in a microservice without writing temporary files to the file system.
 */
