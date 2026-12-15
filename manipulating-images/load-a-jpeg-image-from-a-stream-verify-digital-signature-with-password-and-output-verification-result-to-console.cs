// HOW-TO: Verify JPEG Digital Signature From Stream Using Password In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.jpg";
            string password = "myPass";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (FileStream stream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            {
                using (Image image = Image.Load(stream))
                {
                    if (image is RasterImage rasterImage)
                    {
                        bool isSigned = rasterImage.IsDigitalSigned(password);
                        Console.WriteLine(isSigned ? "Signature verified." : "Signature not valid.");
                    }
                    else
                    {
                        Console.WriteLine("Image format not supported for digital signature verification.");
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
 * 1. When you need to ensure a received JPEG file hasn't been tampered with by checking its embedded digital signature before processing it in a C# application.
 * 2. When a server receives JPEG images over a network stream and must authenticate them using a shared password to comply with security policies.
 * 3. When you store signed JPEG photos in a database and later load them from a FileStream to confirm their integrity during a batch import.
 * 4. When integrating Aspose.Imaging into a document workflow that requires validation of digitally signed images before they are displayed to end users.
 * 5. When building a desktop tool that reads user‑provided JPEG files and reports whether the embedded signature matches the expected password.
 */
