// HOW-TO: Save EMF Image to File Stream in C# Using Aspose.Imaging (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Emf;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.emf";
            string outputPath = "output.emf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                using (Image image = Image.Load(inputPath))
                {
                    EmfImage emfImage = image as EmfImage;
                    if (emfImage == null)
                    {
                        Console.Error.WriteLine("Input file is not an EMF image.");
                        return;
                    }

                    emfImage.Save(outputStream);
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
 * 1. When a server application needs to copy or re‑save an EMF file without loading the whole image into memory, using a FileStream for efficient I/O.
 * 2. When generating reports that embed EMF graphics and you must write the image directly to a response stream or temporary file.
 * 3. When processing a batch of EMF assets and want to preserve the original format while minimizing disk I/O overhead.
 * 4. When integrating Aspose.Imaging into a C# service that streams EMF images to clients over a network connection.
 * 5. When updating or normalizing EMF files in a cloud workflow and you require a safe way to write the image back to storage using a stream.
 */
