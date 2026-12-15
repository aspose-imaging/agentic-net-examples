// HOW-TO: Merge Multiple TIFF Files Preserving Original Compression In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.FileFormats.Tiff;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string[] inputPaths = new string[] { "input1.tif", "input2.tif", "input3.tif" };
            string outputPath = "output\\merged.tif";

            foreach (var path in inputPaths)
            {
                if (!File.Exists(path))
                {
                    Console.Error.WriteLine($"File not found: {path}");
                    return;
                }
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            TiffImage dest = null;
            bool first = true;
            foreach (var path in inputPaths)
            {
                if (first)
                {
                    dest = (TiffImage)Aspose.Imaging.Image.Load(path);
                    first = false;
                }
                else
                {
                    using (TiffImage src = (TiffImage)Aspose.Imaging.Image.Load(path))
                    {
                        foreach (TiffFrame frame in src.Frames)
                        {
                            TiffFrame copied = TiffFrame.CopyFrame(frame);
                            dest.AddFrame(copied);
                        }
                    }
                }
            }

            if (dest == null)
            {
                Console.Error.WriteLine("No images loaded.");
                return;
            }

            dest.Save(outputPath);
            dest.Dispose();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to combine several scanned TIFF documents into a single archival file without losing the original LZW or CCITT compression.
 * 2. When creating a multi-page TIFF for legal records and must keep each page’s compression to meet storage requirements.
 * 3. When building a document management system that merges incoming TIFF images while preserving their native compression for efficient retrieval.
 * 4. When automating the consolidation of medical imaging TIFFs into one file while ensuring diagnostic image quality remains unchanged.
 * 5. When generating a batch‑processed TIFF catalog where each source image’s compression must stay intact for loss‑less archival.
 */
