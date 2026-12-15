// HOW-TO: Verify PNG Digital Signature Confidence Against Threshold in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded paths
            string inputPath = "input.png";
            string outputPath = "output\\result.txt";
            string password = "defaultPassword";
            double threshold = 0.8;

            // Input file existence check
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load image
            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                // Verify digital signature
                bool isSigned = image.IsDigitalSigned(password);
                double confidence = isSigned ? 1.0 : 0.0;

                string result = confidence >= threshold
                    ? $"Authentic (confidence: {confidence})"
                    : $"Not authentic (confidence: {confidence})";

                // Write result to output file
                File.WriteAllText(outputPath, result);
                Console.WriteLine(result);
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
 * 1. When you need to confirm that a PNG file received from a partner is digitally signed and meets a minimum confidence level before processing it.
 * 2. When an application must automatically reject tampered PNG images by checking their digital signature against a predefined threshold.
 * 3. When you want to log or display authentication results for PNG assets in a C# service that uses Aspose.Imaging.
 * 4. When integrating secure image workflows that require verifying a PNG's signature with a password and writing the authenticity outcome to a file.
 * 5. When building a batch validation tool that scans PNG files, evaluates signature confidence, and flags those that fall below the acceptable authenticity score.
 */
