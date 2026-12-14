// HOW-TO: Extract Each Frame From Multi‑Page DICOM And Save As PNG In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Dicom;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.dcm";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (DicomImage dicom = (DicomImage)Image.Load(inputPath))
            {
                if (dicom is IMultipageImage multipage)
                {
                    for (int i = 0; i < multipage.PageCount; i++)
                    {
                        Image page = multipage.Pages[i];
                        string outputDir = "output";
                        string outputPath = Path.Combine(outputDir, $"frame_{i}.png");
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                        PngOptions options = new PngOptions();
                        page.Save(outputPath, options);
                        page.Dispose();
                    }
                }
                else
                {
                    Console.Error.WriteLine("The DICOM image does not contain multiple pages.");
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
 * 1. When a radiology application needs to display individual slices of a DICOM series as PNG thumbnails for a web viewer.
 * 2. When a medical research pipeline must convert each frame of a multi‑frame DICOM into separate PNG files for machine‑learning preprocessing.
 * 3. When a hospital information system wants to archive each DICOM frame as a lossless PNG for long‑term storage or compliance.
 * 4. When a developer builds a diagnostic reporting tool that extracts PNG images from multi‑page DICOMs to embed in PDF reports.
 * 5. When an imaging integration service must split a multi‑frame DICOM into separate PNG files to send to third‑party analysis services.
 */
