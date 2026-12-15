// HOW-TO: Extract TIFF Clipping Paths and Save as SVG Files in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.tif";
        string outputDirectory = "output_paths";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputDirectory) ?? ".");

        try
        {
            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                var tiffImage = (TiffImage)image;
                var frame = tiffImage.ActiveFrame;
                var pathResources = frame.PathResources;

                int index = 0;
                foreach (var pathResource in pathResources)
                {
                    string svgPath = Path.Combine(outputDirectory, $"path_{index++}.svg");
                    Directory.CreateDirectory(Path.GetDirectoryName(svgPath) ?? ".");

                    using (Aspose.Imaging.Image svgImg = Aspose.Imaging.Image.Create(new SvgOptions(), frame.Width, frame.Height))
                    {
                        var svgImage = (SvgImage)svgImg;
                        var graphics = new Aspose.Imaging.Graphics(svgImage);
                        var pen = new Aspose.Imaging.Pen(Aspose.Imaging.Color.Black);

                        var graphicsPath = Aspose.Imaging.FileFormats.Tiff.PathResources.PathResourceConverter.ToGraphicsPath(
                            new[] { pathResource }, frame.Size);

                        graphics.DrawPath(pen, graphicsPath);
                        svgImage.Save(svgPath);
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
 * 1. When you need to convert embedded vector clipping paths from a multi‑page TIFF into separate SVG files for web publishing or further editing.
 * 2. When a printing workflow requires extracting TIFF cut‑out shapes to reuse them as scalable vector graphics in design software.
 * 3. When automating archival of TIFF metadata, you can export each frame’s path resources as SVG to preserve vector outlines.
 * 4. When building a GIS or CAD application that consumes TIFF raster data but needs the original vector boundaries for overlay analysis.
 * 5. When creating an image‑to‑vector conversion tool that extracts TIFF clipping paths and saves them as SVG for use in responsive UI components.
 */
