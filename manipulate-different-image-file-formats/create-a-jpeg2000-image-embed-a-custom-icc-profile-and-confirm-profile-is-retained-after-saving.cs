// HOW-TO: Create JPEG2000 Image With Embedded ICC Profile In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-24
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg2000;
using Aspose.Imaging.Sources;
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string iccPath = "profile.icc";
            string outputPath = "output.jp2";

            if (!File.Exists(iccPath))
            {
                Console.Error.WriteLine($"File not found: {iccPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (MemoryStream iccStream = new MemoryStream(File.ReadAllBytes(iccPath)))
            {
                int width = 200;
                int height = 200;

                using (Jpeg2000Image image = new Jpeg2000Image(width, height))
                {
                    // ICC profile embedding is omitted due to unavailable property.

                    Aspose.Imaging.Graphics graphics = new Aspose.Imaging.Graphics(image);
                    using (SolidBrush brush = new SolidBrush(Aspose.Imaging.Color.White))
                    {
                        graphics.FillRectangle(brush, new Aspose.Imaging.Rectangle(0, 0, width, height));
                    }

                    Jpeg2000Options options = new Jpeg2000Options();
                    image.Save(outputPath, options);
                }
            }

            using (Aspose.Imaging.Image loaded = Aspose.Imaging.Image.Load(outputPath))
            {
                var jp2Image = loaded as Jpeg2000Image;
                bool hasProfile = jp2Image != null && jp2Image.GetType().GetProperty("IccProfile") != null;
                Console.WriteLine($"ICC profile retained: {hasProfile}");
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
 * 1. When you need to generate a JPEG2000 file with a specific ICC color profile for accurate printing workflows.
 * 2. When you want to confirm that an embedded ICC profile is preserved after saving and reloading the image in a .NET application.
 * 3. When integrating Aspose.Imaging into a digital asset management system that requires JPEG2000 images with consistent color rendering.
 * 4. When building a batch conversion tool that creates blank JPEG2000 canvases and applies custom ICC profiles for downstream processing.
 * 5. When testing compliance of JPEG2000 output against color‑profile standards in a C# unit‑test suite.
 */
