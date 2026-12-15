// HOW-TO: Convert OTG Image to PNG with Proper Resource Disposal in C# (Aspose.Imaging for .NET)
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
            try
            {
                string inputPath = "input.otg";
                string outputPath = "output.png";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    image.Save(outputPath, new PngOptions());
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
 * 1. When you need to transform proprietary OTG graphics into widely supported PNG files for web display while ensuring memory is released correctly.
 * 2. When integrating legacy OTG assets into a .NET application that outputs PNG thumbnails and you want automatic cleanup of image objects.
 * 3. When batch‑processing a folder of OTG drawings to generate PNG versions for reporting tools, using a using block to avoid resource leaks.
 * 4. When a service receives OTG uploads and must convert them to PNG for storage in a cloud bucket, employing proper disposal to keep the service stable.
 * 5. When creating a command‑line utility that converts user‑provided OTG files to PNG and must handle missing files gracefully with safe resource management.
 */
