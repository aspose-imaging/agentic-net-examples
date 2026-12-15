// HOW-TO: Convert CMX to JPEG with Configurable Quality Setting in C# (Aspose.Imaging for .NET)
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

namespace CmxToJpegConverter
{
    class Program
    {
        static void Main()
        {
            string inputPath = "input.cmx";
            string outputPath = "output/output.jpg";
            string configPath = "config.txt";

            try
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                int quality = 90; // default quality
                if (File.Exists(configPath))
                {
                    string text = File.ReadAllText(configPath);
                    if (int.TryParse(text.Trim(), out int parsedQuality))
                    {
                        quality = parsedQuality;
                    }
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                var jpegOptions = new JpegOptions
                {
                    Quality = quality
                };

                using (Image image = Image.Load(inputPath))
                {
                    image.Save(outputPath, jpegOptions);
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
 * 1. When a desktop publishing workflow needs to generate web‑ready JPEG previews from legacy CMX files while allowing the image quality to be adjusted via a configuration file.
 * 2. When an automated build script must convert CMX assets to JPEG for inclusion in a mobile app, using a configurable quality value to balance file size and visual fidelity.
 * 3. When a document management system imports CMX drawings and stores them as JPEG thumbnails, reading the desired compression level from a settings file.
 * 4. When a batch conversion tool processes a folder of CMX diagrams and saves them as JPEG images, letting end‑users change the output quality without recompiling the code.
 * 5. When a legacy graphics pipeline needs to replace CMX files with JPEGs for faster loading in a web portal, and the quality parameter must be read from an external config to meet different client requirements.
 */
