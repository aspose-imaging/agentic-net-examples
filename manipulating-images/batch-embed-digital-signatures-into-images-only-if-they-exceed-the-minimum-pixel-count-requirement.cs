// HOW-TO: Batch Embed Digital Signatures Into Large Images Using C# (Aspose.Imaging for .NET)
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
            // Hardcoded paths
            string inputFolder = "input";
            string outputFolder = "output";
            string password = "Secret123";

            // Ensure input folder exists
            if (!Directory.Exists(inputFolder))
            {
                Console.Error.WriteLine($"Input folder not found: {inputFolder}");
                return;
            }

            // Process each file in the input folder
            foreach (string inputPath in Directory.GetFiles(inputFolder))
            {
                // Input file existence check (as required)
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                // Load image
                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    // Minimum pixel count requirement: 16,384 total pixels
                    if ((long)image.Width * image.Height < 16384)
                    {
                        Console.WriteLine($"Skipping {Path.GetFileName(inputPath)}: insufficient pixel count.");
                        continue;
                    }

                    // Embed digital signature using the provided password
                    image.EmbedDigitalSignature(password);

                    // Prepare output path
                    string outputPath = Path.Combine(outputFolder, Path.GetFileName(inputPath));

                    // Ensure output directory exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    // Save signed image
                    image.Save(outputPath);
                    Console.WriteLine($"Signed and saved: {outputPath}");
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
 * 1. When a company needs to protect a collection of high‑resolution product photos by embedding a password‑protected digital signature only on images that meet a minimum size requirement.
 * 2. When a legal firm wants to batch‑sign scanned documents in PNG or JPEG format, skipping any pages that are too small to be considered valid evidence.
 * 3. When a cloud service processes user‑uploaded images and must add a digital watermark to images larger than 128 × 128 pixels before storing them in a secure bucket.
 * 4. When an e‑commerce platform automatically signs catalog images that exceed 16,384 total pixels to ensure authenticity while ignoring thumbnail files.
 * 5. When a developer builds a desktop utility that iterates through a folder, embeds a secret password‑based signature into qualifying images, and saves the signed copies to an output directory.
 */
