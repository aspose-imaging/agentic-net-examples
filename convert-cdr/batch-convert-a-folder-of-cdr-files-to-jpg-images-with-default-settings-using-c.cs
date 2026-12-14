// HOW-TO: Batch Convert CDR Files to JPG in C# Using Aspose.Imaging (Aspose.Imaging for .NET)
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

namespace BatchCdrToJpg
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputFolder = @"C:\InputCdr";
                string outputFolder = @"C:\OutputJpg";

                foreach (string inputPath in Directory.GetFiles(inputFolder, "*.cdr"))
                {
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(inputPath) + ".jpg");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (Image image = Image.Load(inputPath))
                    {
                        var options = new JpegOptions();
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
 * 1. When you need to generate web‑ready JPEG previews of a large collection of CorelDRAW (.cdr) designs automatically.
 * 2. When a migration project requires converting legacy CDR assets to JPG for inclusion in a .NET reporting system.
 * 3. When an e‑commerce platform must batch‑process vendor‑supplied CDR logos into JPEG thumbnails for product listings.
 * 4. When a desktop application has to export user‑created CDR drawings to JPEG for easy sharing via email or social media.
 * 5. When a scheduled service must periodically scan a folder of CDR files and save them as JPEG images for archival or backup purposes.
 */
