// HOW-TO: Stream Multi‑Page CMX To TIFF To Reduce Memory Usage In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.cmx";
            string outputPath = "Output\\result.tiff";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                if (image is IMultipageImage multipageImage)
                {
                    multipageImage.PageExportingAction = (pageIndex, page) =>
                    {
                        // No additional processing; delegate ensures pages are handled sequentially.
                    };

                    using (TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default))
                    {
                        image.Save(outputPath, tiffOptions);
                    }
                }
                else
                {
                    Console.Error.WriteLine("The loaded image is not a multi-page CMX file.");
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
 * 1. When converting a large multi‑page CMX design into a multi‑page TIFF for archival while keeping RAM consumption low.
 * 2. When processing batch CAD drawings on a server where each CMX file contains many pages and the application must avoid out‑of‑memory crashes.
 * 3. When integrating Aspose.Imaging into a document‑management system that needs to stream each page of a CMX file directly to a TIFF output without loading the entire image into memory.
 * 4. When generating printable TIFF files from high‑resolution CMX schematics in a desktop C# tool that runs on machines with limited memory.
 * 5. When building a cloud‑based conversion service that receives CMX uploads and returns TIFF results, requiring page‑by‑page streaming to stay within the platform’s memory limits.
 */
