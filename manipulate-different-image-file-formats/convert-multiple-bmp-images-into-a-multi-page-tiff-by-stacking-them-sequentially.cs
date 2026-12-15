// HOW-TO: Create Multi‑Page TIFF From Multiple BMP Files In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string input1 = "Input\\image1.bmp";
            string input2 = "Input\\image2.bmp";
            string input3 = "Input\\image3.bmp";
            string outputPath = "Output\\output.tif";

            if (!File.Exists(input1))
            {
                Console.Error.WriteLine($"File not found: {input1}");
                return;
            }
            if (!File.Exists(input2))
            {
                Console.Error.WriteLine($"File not found: {input2}");
                return;
            }
            if (!File.Exists(input3))
            {
                Console.Error.WriteLine($"File not found: {input3}");
                return;
            }

            using (BmpImage firstBmp = (BmpImage)Image.Load(input1))
            {
                int width = firstBmp.Width;
                int height = firstBmp.Height;

                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                using (TiffImage tiff = (TiffImage)Image.Create(tiffOptions, width, height))
                {
                    tiff.SavePixels(tiff.Bounds, ((RasterImage)firstBmp).LoadPixels(firstBmp.Bounds));

                    string[] remainingInputs = new[] { input2, input3 };
                    foreach (string path in remainingInputs)
                    {
                        using (BmpImage bmp = (BmpImage)Image.Load(path))
                        {
                            tiff.AddFrame(new TiffFrame(tiffOptions, bmp.Width, bmp.Height));
                            var newFrame = tiff.Frames[tiff.Frames.Count() - 1];
                            newFrame.SavePixels(newFrame.Bounds, ((RasterImage)bmp).LoadPixels(bmp.Bounds));
                        }
                    }

                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                    tiff.Save(outputPath);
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
 * 1. When you need to combine several BMP scans into a single multi‑page TIFF for long‑term archival or document management.
 * 2. When generating a report that stacks BMP charts or graphs into one TIFF file that can be opened by standard image viewers.
 * 3. When preparing fax‑ready documents by converting multiple BMP pages into a multi‑page TIFF before sending to a fax gateway.
 * 4. When converting BMP frames captured from a camera or video feed into a single TIFF to simplify preview and distribution.
 * 5. When consolidating BMP medical images (e.g., X‑ray slices) into one TIFF file to streamline patient record handling.
 */
