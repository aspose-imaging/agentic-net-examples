// HOW-TO: Asynchronously Convert DICOM To PNG Using Task.Run In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace DicomToPngAsync
{
    class Program
    {
        static async Task Main()
        {
            try
            {
                string inputPath = "input.dcm";
                string outputPath = "output\\output.png";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                await Task.Run(() =>
                {
                    using (Image image = Image.Load(inputPath))
                    {
                        var options = new PngOptions();
                        image.Save(outputPath, options);
                    }
                });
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
 * 1. When a medical imaging application needs to display DICOM scans as PNG thumbnails without freezing the user interface.
 * 2. When a desktop health‑records system must batch‑convert large numbers of DICOM files to PNG format while keeping the UI responsive.
 * 3. When a radiology viewer wants to export a selected DICOM image to PNG for sharing with non‑medical colleagues using asynchronous code.
 * 4. When a C# WinForms or WPF program processes patient scans and must save them as PNG files on a background thread to avoid UI lag.
 * 5. When a healthcare integration service converts incoming DICOM files to PNG for web display, ensuring the conversion runs off the main thread.
 */
