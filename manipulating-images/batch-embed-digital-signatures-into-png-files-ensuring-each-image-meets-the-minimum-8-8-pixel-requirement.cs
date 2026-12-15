// HOW-TO: Batch Embed Digital Signatures into PNG Images with Size Check in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = @"C:\Images\Input";
            string outputPath = @"C:\Images\Output";
            string password = "SecretPwd";

            Directory.CreateDirectory(outputPath);

            foreach (string file in Directory.GetFiles(inputPath, "*.png"))
            {
                if (!File.Exists(file))
                {
                    Console.Error.WriteLine($"File not found: {file}");
                    continue;
                }

                string outFile = Path.Combine(outputPath, Path.GetFileName(file));
                Directory.CreateDirectory(Path.GetDirectoryName(outFile));

                try
                {
                    using (Image img = Image.Load(file))
                    {
                        RasterImage raster = img as RasterImage;
                        if (raster == null)
                        {
                            Console.Error.WriteLine($"Not a raster image: {file}");
                            continue;
                        }

                        if (raster.Width < 8 || raster.Height < 8 || raster.Width * raster.Height < 16384)
                        {
                            Console.Error.WriteLine($"Image too small for digital signature: {file}");
                            continue;
                        }

                        raster.EmbedDigitalSignature(password);
                        raster.Save(outFile);
                    }
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error processing {file}: {ex.Message}");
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
 * 1. When you need to protect a collection of PNG assets by adding a password‑protected digital signature before distribution.
 * 2. When you must ensure each PNG meets a minimum resolution (at least 8×8 pixels) before embedding a signature to avoid processing errors.
 * 3. When you want to automate signing of all PNG files in a folder and save the signed copies to a separate output directory.
 * 4. When you need to log or handle missing or non‑raster files gracefully while batch processing images for compliance.
 * 5. When you are building a C# application that must embed a secret password into PNG files for later verification or tamper detection.
 */
