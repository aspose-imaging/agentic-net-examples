// HOW-TO: Convert Embedded OTG File To PNG And Save With Aspose.Imaging C# (Aspose.Imaging for .NET)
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

namespace OtgToPngConverter
{
    class Program
    {
        static void Main()
        {
            string outputPath = "ConvertedImages/output.png";

            try
            {
                // Ensure the output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

                // Load OTG file from embedded resource
                var assembly = typeof(Program).Assembly;
                const string resourceName = "OtgToPngConverter.Resources.sample.otg";

                using (Stream resourceStream = assembly.GetManifestResourceStream(resourceName))
                {
                    if (resourceStream == null)
                    {
                        Console.Error.WriteLine($"Embedded resource not found: {resourceName}");
                        return;
                    }

                    using (Image image = Image.Load(resourceStream))
                    {
                        var pngOptions = new PngOptions();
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
 * 1. When you need to display a proprietary OTG diagram in a web page that only supports PNG images.
 * 2. When you package OTG assets inside a .NET assembly and must extract and convert them at runtime for reporting.
 * 3. When an automated build process must generate PNG thumbnails from OTG resources for documentation.
 * 4. When a desktop application stores OTG icons as embedded resources and requires them in PNG format for UI rendering.
 * 5. When migrating legacy OTG assets to a modern image pipeline and want to programmatically convert them without manual file handling.
 */
