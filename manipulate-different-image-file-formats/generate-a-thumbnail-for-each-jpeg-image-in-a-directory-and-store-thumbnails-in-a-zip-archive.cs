// HOW-TO: Create JPEG Thumbnails and Save Them to a Zip File in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";
            string outputZipPath = "thumbnails.zip";

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputZipPath) ?? ".");

            var jpegFiles = Directory.GetFiles(inputDirectory, "*.*", SearchOption.TopDirectoryOnly);
            using (var zip = new System.IO.Compression.ZipArchive(File.Open(outputZipPath, FileMode.Create), System.IO.Compression.ZipArchiveMode.Create))
            {
                foreach (var filePath in jpegFiles)
                {
                    if (!File.Exists(filePath))
                    {
                        Console.Error.WriteLine($"File not found: {filePath}");
                        return;
                    }

                    string extension = Path.GetExtension(filePath).ToLowerInvariant();
                    if (extension != ".jpg" && extension != ".jpeg")
                    {
                        continue;
                    }

                    using (JpegImage image = (JpegImage)Image.Load(filePath))
                    {
                        const int maxSize = 100;
                        double ratio = Math.Min((double)maxSize / image.Width, (double)maxSize / image.Height);
                        int thumbWidth = Math.Max(1, (int)(image.Width * ratio));
                        int thumbHeight = Math.Max(1, (int)(image.Height * ratio));

                        image.Resize(thumbWidth, thumbHeight);

                        using (var ms = new MemoryStream())
                        {
                            var jpegOptions = new JpegOptions
                            {
                                Quality = 75
                            };
                            image.Save(ms, jpegOptions);
                            byte[] thumbBytes = ms.ToArray();

                            string entryName = Path.GetFileNameWithoutExtension(filePath) + "_thumb.jpg";
                            var entry = zip.CreateEntry(entryName);
                            using (var entryStream = entry.Open())
                            {
                                entryStream.Write(thumbBytes, 0, thumbBytes.Length);
                            }
                        }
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
 * 1. When you need to generate small preview images of a batch of JPEG photos for a web gallery and deliver them as a single downloadable zip archive.
 * 2. When an e‑commerce platform wants to create fixed‑size thumbnail versions of product JPEG images to reduce page load time and bundle them for bulk upload.
 * 3. When a desktop application must process user‑selected JPEG files, resize them to a consistent thumbnail dimension, and store the results in a zip file for backup or sharing.
 * 4. When a digital asset management system requires automated thumbnail creation for newly added JPEG assets and archives the thumbnails for offline review.
 * 5. When a reporting tool needs to embed compact JPEG thumbnails inside a zipped attachment that is sent via email to stakeholders.
 */
