// HOW-TO: Detect TGA Image File Format with Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-15
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;

namespace TgaFormatDetector
{
    class Program
    {
        static void Main()
        {
            string inputPath = "input.tga";
            string outputPath = "output.txt";

            try
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

                var fileFormat = Image.GetFileFormat(inputPath);
                Console.WriteLine($"Detected format: {fileFormat}");

                File.WriteAllText(outputPath, fileFormat.ToString());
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
 * 1. When a game development pipeline receives unknown TGA assets, you can verify the image format before converting or processing them.
 * 2. When building an automated import tool that validates uploaded graphics, detecting the TGA file format ensures only supported images are accepted.
 * 3. When generating a report of image assets, you may need to log each file’s format, and this code extracts the format for inclusion in the report.
 * 4. When troubleshooting corrupted or mislabeled image files, quickly identifying the actual TGA format helps pinpoint the source of the issue.
 * 5. When creating a batch script that sorts images into folders by type, detecting the TGA format allows you to move those files to the correct directory.
 */
