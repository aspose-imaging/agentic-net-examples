// HOW-TO: How To Convert JPG To PSD With Error Handling In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output/output.psd";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var options = new PsdOptions();
                try
                {
                    image.Save(outputPath, options);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Failed to save PSD: {ex.Message}");
                }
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
 * 1. When a web service needs to receive user‑uploaded JPEG images and store them as layered Photoshop files while safely handling file‑system errors.
 * 2. When an automated batch job converts product photos from JPG to PSD for further editing in Photoshop and must log any failures without crashing.
 * 3. When a desktop application lets users export edited JPEGs to PSD format and needs to verify the source file exists and report save errors to the user.
 * 4. When a cloud function processes image assets, creates the required output folder, and must capture exceptions during the Aspose.Imaging Save operation for diagnostics.
 * 5. When integrating Aspose.Imaging into a CI pipeline that generates PSD files from JPEG sources and requires robust error logging to troubleshoot build failures.
 */
