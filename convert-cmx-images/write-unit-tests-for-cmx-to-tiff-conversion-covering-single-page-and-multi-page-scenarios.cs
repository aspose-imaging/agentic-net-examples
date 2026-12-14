// HOW-TO: Convert CMX to TIFF with Single and Multi‑Page Support in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Cmx;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define paths
            string inputSingle = Path.Combine("Input", "single.cmx");
            string outputSingle = Path.Combine("Output", "single.tiff");
            string inputMulti = Path.Combine("Input", "multi.cmx");
            string outputMulti = Path.Combine("Output", "multi.tiff");

            // Ensure output directories exist
            Directory.CreateDirectory(Path.GetDirectoryName(outputSingle));
            Directory.CreateDirectory(Path.GetDirectoryName(outputMulti));

            // Single‑page conversion
            if (!File.Exists(inputSingle))
            {
                Console.Error.WriteLine($"File not found: {inputSingle}");
            }
            else
            {
                using (CmxImage cmx = (CmxImage)Image.Load(inputSingle))
                {
                    using (TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default))
                    {
                        cmx.Save(outputSingle, tiffOptions);
                        Console.WriteLine("Single‑page CMX to TIFF conversion succeeded.");
                    }
                }
            }

            // Multi‑page conversion
            if (!File.Exists(inputMulti))
            {
                Console.Error.WriteLine($"File not found: {inputMulti}");
            }
            else
            {
                using (CmxImage cmx = (CmxImage)Image.Load(inputMulti))
                {
                    // Verify multi‑page
                    if (cmx is IMultipageImage multipage && multipage.PageCount > 1)
                    {
                        using (TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default))
                        {
                            cmx.Save(outputMulti, tiffOptions);
                            Console.WriteLine("Multi‑page CMX to TIFF conversion succeeded.");
                        }
                    }
                    else
                    {
                        Console.Error.WriteLine("The provided CMX file is not multi‑page.");
                    }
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
 * 1. When a developer needs to batch‑convert legacy CMX vector drawings to TIFF for archival or printing.
 * 2. When an application must preserve multi‑page CMX documents as multi‑page TIFF files for compatibility with document management systems.
 * 3. When a service has to validate the existence of source CMX files and create missing output directories before conversion.
 * 4. When a .NET program requires programmatic conversion of CMX images while handling both single‑page and multi‑page scenarios using Aspose.Imaging.
 * 5. When a developer wants to log conversion results and errors to the console for monitoring automated image processing pipelines.
 */
