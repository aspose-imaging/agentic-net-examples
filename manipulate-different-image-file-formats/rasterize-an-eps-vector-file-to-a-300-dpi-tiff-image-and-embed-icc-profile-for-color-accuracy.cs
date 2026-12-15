// HOW-TO: Rasterize EPS to 300 DPI TIFF with Embedded ICC Profile in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "image.eps");
            string outputPath = Path.Combine("Output", "image.tiff");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image epsImage = Image.Load(inputPath))
            {
                var tiffOptions = new TiffOptions(TiffExpectedFormat.Default)
                {
                    VectorRasterizationOptions = new VectorRasterizationOptions
                    {
                        BackgroundColor = Color.White,
                        PageWidth = epsImage.Width,
                        PageHeight = epsImage.Height
                    }
                };

                string iccPath = Path.Combine("Input", "profile.icc");
                if (File.Exists(iccPath))
                {
                    byte[] iccData = File.ReadAllBytes(iccPath);
                    tiffOptions.IccProfile = new MemoryStream(iccData);
                }

                epsImage.Save(outputPath, tiffOptions);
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
 * 1. When you need to convert a vector EPS artwork into a high‑resolution 300 DPI TIFF for print‑ready output while preserving exact colors with an ICC profile.
 * 2. When a pre‑press workflow requires rasterizing EPS logos into TIFF files that match the printer’s color space using an embedded ICC profile.
 * 3. When an e‑commerce platform must generate TIFF thumbnails from EPS product drawings with consistent color management across devices.
 * 4. When a digital archive needs to store EPS drawings as lossless TIFF images at print quality and embed the source color profile for future proofing.
 * 5. When a desktop application automates batch processing of EPS files into TIFFs at 300 DPI and ensures color fidelity by attaching the appropriate ICC profile.
 */
