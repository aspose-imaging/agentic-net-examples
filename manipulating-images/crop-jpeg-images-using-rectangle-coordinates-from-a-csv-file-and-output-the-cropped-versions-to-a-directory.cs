// HOW-TO: Crop JPEG Images From CSV Coordinates Using Aspose.Imaging In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;

namespace ImageCropper
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded paths
                string csvPath = "input.csv";
                string imagesFolder = "images";
                string outputFolder = "output";

                // Verify CSV file exists
                if (!File.Exists(csvPath))
                {
                    Console.Error.WriteLine($"File not found: {csvPath}");
                    return;
                }

                // Ensure output directory exists
                Directory.CreateDirectory(outputFolder);

                // Read all lines from CSV
                string[] lines = File.ReadAllLines(csvPath);
                foreach (string line in lines)
                {
                    // Skip empty lines
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    // Expected format: filename,x,y,width,height
                    string[] parts = line.Split(',');
                    if (parts.Length < 5)
                        continue; // Invalid line, skip

                    string fileName = parts[0].Trim();
                    if (!int.TryParse(parts[1].Trim(), out int x) ||
                        !int.TryParse(parts[2].Trim(), out int y) ||
                        !int.TryParse(parts[3].Trim(), out int width) ||
                        !int.TryParse(parts[4].Trim(), out int height))
                    {
                        continue; // Invalid numeric values, skip
                    }

                    string inputPath = Path.Combine(imagesFolder, fileName);
                    string outputPath = Path.Combine(outputFolder, fileName);

                    // Check input file existence
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        continue;
                    }

                    // Ensure output directory exists (in case of subfolders)
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (RasterImage rasterImage = (RasterImage)Image.Load(inputPath))
                    {
                        // Ensure image data is cached
                        if (!rasterImage.IsCached)
                        {
                            rasterImage.CacheData();
                        }

                        // Create rectangle and crop
                        Aspose.Imaging.Rectangle rectangle = new Aspose.Imaging.Rectangle(x, y, width, height);
                        rasterImage.Crop(rectangle);

                        // Save cropped image
                        rasterImage.Save(outputPath);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to batch‑process product photos by cropping each image to a region defined in a spreadsheet for an e‑commerce catalog.
 * 2. When you must extract specific sections from scanned JPEG receipts based on coordinates stored in a CSV for accounting automation.
 * 3. When a marketing team provides a list of thumbnail dimensions and positions, and you need to generate the cropped images automatically for a website.
 * 4. When you are preparing image assets for a machine‑learning dataset and the crop regions are listed in a CSV file.
 * 5. When you want to automate the removal of watermarks from JPEG files by cropping out a known rectangle defined in a CSV.
 */
