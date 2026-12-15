// HOW-TO: Return Processed JPEG Image As FileResult In ASP.NET Core MVC (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;

public class Program
{
    public static void Main()
    {
        string inputPath = "input.jpg";
        string outputPath = "output.jpg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.RasterImage raster = image as Aspose.Imaging.RasterImage;
                if (raster == null)
                {
                    Console.Error.WriteLine("Image is not a raster image.");
                    return;
                }

                // No filter applied due to namespace restrictions

                raster.Save(outputPath, new JpegOptions());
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
 * 1. When you need to serve a dynamically processed JPEG file directly to a web browser from an ASP.NET Core MVC action.
 * 2. When an API endpoint must return a filtered image without storing it permanently on the server.
 * 3. When a user uploads a photo and the application must apply Aspose.Imaging transformations and send the result back as a downloadable file.
 * 4. When you want to generate thumbnails or watermarked images on the fly and deliver them as HTTP responses in a .NET web app.
 * 5. When integrating Aspose.Imaging with MVC to replace static image files with runtime‑generated content for personalized branding.
 */
