// HOW-TO: Batch Convert WebP Images to GIF Using Config File in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Webp;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded configuration file path
            string configPath = "config.txt";

            // Validate configuration file existence
            if (!File.Exists(configPath))
            {
                Console.Error.WriteLine($"File not found: {configPath}");
                return;
            }

            // Read configuration
            string sourceDir = null;
            string destDir = null;
            foreach (var line in File.ReadAllLines(configPath))
            {
                var trimmed = line.Trim();
                if (trimmed.StartsWith("#") || string.IsNullOrEmpty(trimmed))
                    continue;

                var parts = trimmed.Split(new[] { '=' }, 2);
                if (parts.Length != 2)
                    continue;

                var key = parts[0].Trim().ToLowerInvariant();
                var value = parts[1].Trim();

                if (key == "sourcedir")
                    sourceDir = value;
                else if (key == "destdir")
                    destDir = value;
            }

            // Ensure source and destination directories are specified
            if (string.IsNullOrEmpty(sourceDir) || string.IsNullOrEmpty(destDir))
            {
                Console.Error.WriteLine("Configuration must specify SourceDir and DestDir.");
                return;
            }

            // Ensure destination directory exists
            Directory.CreateDirectory(destDir);

            // Get all WebP files in source directory
            if (!Directory.Exists(sourceDir))
            {
                Console.Error.WriteLine($"File not found: {sourceDir}");
                return;
            }

            var webpFiles = Directory.GetFiles(sourceDir, "*.webp");
            foreach (var inputPath in webpFiles)
            {
                // Validate each input file
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                // Determine output path
                string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".gif";
                string outputPath = Path.Combine(destDir, outputFileName);

                // Ensure output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                // Load WebP image and save as GIF
                using (Image image = Image.Load(inputPath))
                {
                    image.Save(outputPath, new GifOptions());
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
 * 1. When you need to automatically convert a large collection of WebP graphics to animated GIFs for web publishing without hard‑coding paths.
 * 2. When a CI/CD pipeline must read source and output folders from a config file to process image assets during build time.
 * 3. When a desktop utility has to batch‑process user‑uploaded WebP files into GIFs for compatibility with legacy browsers.
 * 4. When you want to separate environment‑specific directories (development, staging, production) from code by using a simple text configuration for image conversion.
 * 5. When a server‑side service must iterate through a folder of WebP icons and generate GIF equivalents for email newsletters or social media posts.
 */
