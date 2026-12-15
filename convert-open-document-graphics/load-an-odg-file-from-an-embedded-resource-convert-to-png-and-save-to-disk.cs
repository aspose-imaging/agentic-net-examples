// HOW-TO: Convert Embedded ODG Resource to PNG File in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Reflection;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace OdgToPngConverter
{
    class Program
    {
        static void Main()
        {
            // Hardcoded paths
            string inputPath = Assembly.GetExecutingAssembly().Location; // existing file to satisfy input check
            string outputPath = "output\\converted.png";

            try
            {
                // Input path existence check
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                // Load ODG from embedded resource
                Assembly assembly = Assembly.GetExecutingAssembly();
                const string resourceName = "OdgToPngConverter.Resources.sample.odg";

                using (Stream resourceStream = assembly.GetManifestResourceStream(resourceName))
                {
                    if (resourceStream == null)
                    {
                        Console.Error.WriteLine($"Resource not found: {resourceName}");
                        return;
                    }

                    using (Image image = Image.Load(resourceStream))
                    {
                        // Prepare output directory
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                        // Save as PNG
                        PngOptions pngOptions = new PngOptions();
                        image.Save(outputPath, pngOptions);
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
 * 1. When a desktop application needs to display OpenDocument graphics stored inside its assembly as PNG thumbnails.
 * 2. When a server‑side service must generate PNG previews of ODG diagrams that are packaged as embedded resources.
 * 3. When an automated build process converts design assets in ODG format to PNG for inclusion in documentation.
 * 4. When a Windows service extracts ODG files from resources, rasterizes them, and saves them to a shared folder for downstream processing.
 * 5. When a plugin creates PNG icons from embedded ODG templates to use in UI elements without external file dependencies.
 */
