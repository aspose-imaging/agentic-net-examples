// HOW-TO: Merge Multiple JPEG Images into One File Using Temp Folder in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-11
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputFolder = "Input";
            string tempFolder = "Temp";
            string finalFolder = "Output";

            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(tempFolder);
            Directory.CreateDirectory(finalFolder);

            string[] imageFiles = Directory.GetFiles(inputFolder, "*.jpg");
            if (imageFiles.Length == 0)
            {
                Console.Error.WriteLine("No JPEG files found in input folder.");
                return;
            }

            int totalWidth = 0;
            int maxHeight = 0;

            foreach (string filePath in imageFiles)
            {
                if (!File.Exists(filePath))
                {
                    Console.Error.WriteLine($"File not found: {filePath}");
                    return;
                }

                using (RasterImage img = (RasterImage)Image.Load(filePath))
                {
                    totalWidth += img.Width;
                    if (img.Height > maxHeight)
                        maxHeight = img.Height;
                }
            }

            string tempOutputPath = Path.Combine(tempFolder, "merged.jpg");
            Directory.CreateDirectory(Path.GetDirectoryName(tempOutputPath));

            Source fileSource = new FileCreateSource(tempOutputPath, false);
            JpegOptions jpegOptions = new JpegOptions() { Source = fileSource, Quality = 90 };

            using (JpegImage canvas = (JpegImage)Image.Create(jpegOptions, totalWidth, maxHeight))
            {
                int offsetX = 0;
                foreach (string filePath in imageFiles)
                {
                    if (!File.Exists(filePath))
                    {
                        Console.Error.WriteLine($"File not found: {filePath}");
                        return;
                    }

                    using (RasterImage img = (RasterImage)Image.Load(filePath))
                    {
                        Rectangle bounds = new Rectangle(offsetX, 0, img.Width, img.Height);
                        canvas.SaveArgb32Pixels(bounds, img.LoadArgb32Pixels(img.Bounds));
                        offsetX += img.Width;
                    }
                }
                canvas.Save();
            }

            if (File.Exists(tempOutputPath))
            {
                string finalOutputPath = Path.Combine(finalFolder, "merged.jpg");
                Directory.CreateDirectory(Path.GetDirectoryName(finalOutputPath));
                if (File.Exists(finalOutputPath))
                    File.Delete(finalOutputPath);
                File.Move(tempOutputPath, finalOutputPath);
                Console.WriteLine($"Merged image saved to {finalOutputPath}");
            }
            else
            {
                Console.Error.WriteLine("Failed to create merged image.");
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
 * 1. When you need to combine several JPEG photos into a single panoramic image while ensuring the output is first written to a safe temporary location before final deployment.
 * 2. When an automated batch process must create a composite JPEG from scanned documents and store it temporarily to allow validation before moving it to the production folder.
 * 3. When a web service generates a merged JPEG thumbnail from user‑uploaded images and wants to avoid partial files by writing to a temp directory first.
 * 4. When a desktop application assembles product screenshots into one JPEG banner and uses a temporary folder to guarantee the file is complete before replacing the existing banner.
 * 5. When a scheduled job consolidates security camera JPEG frames into a single image and moves it to the archive folder only after confirming the merge succeeded.
 */
