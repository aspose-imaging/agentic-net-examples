// HOW-TO: Batch Crop Rotate and Resize Images from Folder Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputDirectory = @"C:\Images\Input";
            string outputDirectory = @"C:\Images\Output";

            // Ensure the base output directory exists
            Directory.CreateDirectory(outputDirectory);

            // Processing parameters
            int cropLeft = 10;
            int cropRight = 10;
            int cropTop = 10;
            int cropBottom = 10;
            float rotationAngle = 90f; // degrees
            int resizeWidth = 800;
            int resizeHeight = 600;

            foreach (string inputPath in Directory.GetFiles(inputDirectory))
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileName = Path.GetFileName(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileName);

                // Ensure the directory for the output file exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    // Crop by shifts
                    image.Crop(cropLeft, cropRight, cropTop, cropBottom);

                    // Rotate by specific angle
                    image.Rotate(rotationAngle);

                    // Resize
                    image.Resize(resizeWidth, resizeHeight);

                    // Save the processed image
                    image.Save(outputPath);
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
 * 1. When you need to automatically prepare a large set of product photos by trimming borders, rotating them to portrait orientation, and scaling them to a standard size before uploading to an e‑commerce site.
 * 2. When a desktop application must process scanned documents in bulk, removing unwanted margins, aligning pages, and resizing them to fit a predefined template for archival storage.
 * 3. When a photo‑management tool has to generate thumbnails for an entire gallery, applying a uniform crop, rotating images to a consistent angle, and resizing them to thumbnail dimensions.
 * 4. When a batch conversion script is required to normalize image assets for a mobile app, ensuring each picture is cropped, rotated to landscape, and resized to the app’s required resolution.
 * 5. When a server‑side service needs to clean up user‑uploaded images by cutting off edge artifacts, correcting orientation, and adjusting dimensions before saving them to a cloud bucket.
 */
