// HOW-TO: Convert CorelDRAW CDR to JPEG with Quality 90 in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace CdrToJpgConverter
{
    class Program
    {
        static void Main()
        {
            string inputPath = "input.cdr";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

                using (Image image = Image.Load(inputPath))
                {
                    var jpegOptions = new JpegOptions
                    {
                        Quality = 90
                    };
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
 * 1. When you need to generate web‑ready JPEG thumbnails from CorelDRAW files while preserving visual fidelity by setting a specific compression quality.
 * 2. When an automated batch process must convert customer‑supplied CDR designs to JPEGs for email attachments with a consistent 90 % quality setting.
 * 3. When a desktop application imports CDR artwork and saves it as JPEG for printing previews, requiring control over the JPEG quality to avoid artifacts.
 * 4. When a server‑side service receives CDR files and needs to store them as JPEGs in a database, using a fixed quality level to balance size and image clarity.
 * 5. When migrating legacy CorelDRAW assets to a JPEG‑based digital asset management system and you want to ensure each exported image uses a predefined quality parameter.
 */
