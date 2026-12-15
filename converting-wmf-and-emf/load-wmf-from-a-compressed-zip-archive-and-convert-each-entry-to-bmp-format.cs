// HOW-TO: Extract WMF Images From Zip And Convert To BMP In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.IO.Compression;
using Aspose.Imaging;

namespace WMFZipToBmpConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input zip file and output directory
                string inputZipPath = "input.zip";
                string outputDirectory = "output";

                // Verify input zip file exists
                if (!File.Exists(inputZipPath))
                {
                    Console.Error.WriteLine($"File not found: {inputZipPath}");
                    return;
                }

                // Ensure output directory exists
                Directory.CreateDirectory(outputDirectory);

                // Open the zip archive for reading
                using (FileStream zipFileStream = new FileStream(inputZipPath, FileMode.Open, FileAccess.Read))
                using (ZipArchive archive = new ZipArchive(zipFileStream, ZipArchiveMode.Read))
                {
                    foreach (ZipArchiveEntry entry in archive.Entries)
                    {
                        // Process only files with .wmf extension (case-insensitive)
                        if (string.Equals(Path.GetExtension(entry.FullName), ".wmf", StringComparison.OrdinalIgnoreCase))
                        {
                            // Prepare output BMP file path
                            string outputFileName = Path.GetFileNameWithoutExtension(entry.FullName) + ".bmp";
                            string outputPath = Path.Combine(outputDirectory, outputFileName);

                            // Ensure the directory for the output file exists
                            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                            // Extract entry to a memory stream
                            using (Stream entryStream = entry.Open())
                            using (MemoryStream memoryStream = new MemoryStream())
                            {
                                entryStream.CopyTo(memoryStream);
                                memoryStream.Position = 0;

                                // Load WMF image using Aspose.Imaging
                                using (Image image = Image.Load(memoryStream))
                                {
                                    // Save as BMP
                                    image.Save(outputPath);
                                }
                            }

                            Console.WriteLine($"Converted: {entry.FullName} -> {outputPath}");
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
}

/*
 * Real-World Use Cases:
 * 1. When you need to batch‑process vector WMF files stored in a compressed archive and generate raster BMP files for legacy Windows applications.
 * 2. When an automated workflow must unpack a zip package of design assets and convert each WMF diagram to a bitmap for printing or reporting.
 * 3. When a migration script has to transform archived WMF icons into BMP thumbnails that can be displayed in a .NET desktop UI.
 * 4. When a server‑side service receives zip uploads containing WMF logos and must output BMP versions for compatibility with older image libraries.
 * 5. When you want to extract and convert WMF drawings from a zip backup to BMP files for archival or further image analysis.
 */
