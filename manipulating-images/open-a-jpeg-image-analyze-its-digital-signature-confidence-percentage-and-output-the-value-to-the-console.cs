// HOW-TO: Get Digital Signature Confidence Percentage of a JPEG in C# (Aspose.Imaging for .NET)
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

namespace ImagingNet
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = "input.jpg";
                string password = "password";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    int confidence = image.AnalyzePercentageDigitalSignature(password);
                    Console.WriteLine($"Digital signature confidence: {confidence}%");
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
 * 1. When you need to verify that a received JPEG image has not been tampered with by checking its digital signature confidence before processing it.
 * 2. When integrating secure image workflows, you can programmatically read a JPEG and report the signature confidence to decide whether to accept or reject the file.
 * 3. When building a C# application that audits archived photos, you can extract the digital signature confidence to ensure each image’s authenticity.
 * 4. When implementing compliance checks for regulated industries, you can use this code to confirm that JPEGs contain a valid signed watermark with a measurable confidence level.
 * 5. When troubleshooting image import errors, displaying the digital signature confidence helps identify whether a password‑protected signature is causing the failure.
 */
