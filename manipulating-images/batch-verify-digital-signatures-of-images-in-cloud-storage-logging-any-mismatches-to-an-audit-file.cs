// HOW-TO: Batch Verify Image Digital Signatures and Log Mismatches in C# (Aspose.Imaging for .NET)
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
            // Hardcoded paths
            string inputDirectory = @"C:\Images\Input";
            string auditFilePath = @"C:\Images\audit.txt";
            string password = "SecretPwd";

            // Ensure audit file directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(auditFilePath));

            using (var writer = new StreamWriter(auditFilePath, false))
            {
                // Get all files in the input directory (non‑recursive)
                string[] files = Directory.GetFiles(inputDirectory);

                foreach (string filePath in files)
                {
                    // Verify file existence using the required pattern
                    if (!File.Exists(filePath))
                    {
                        Console.Error.WriteLine($"File not found: {filePath}");
                        return;
                    }

                    // Load image
                    using (Image image = Image.Load(filePath))
                    {
                        // Work only with raster images
                        if (image is RasterImage rasterImage)
                        {
                            bool isSigned = rasterImage.IsDigitalSigned(password);
                            if (!isSigned)
                            {
                                writer.WriteLine($"{filePath} : signature mismatch or not signed");
                            }
                        }
                        else
                        {
                            // Non‑raster images are ignored but logged
                            writer.WriteLine($"{filePath} : not a raster image, skipped");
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
 * 1. When a financial institution needs to ensure that scanned check images stored in a folder have not been tampered with, they can use this code to verify each image’s digital signature and record any mismatches in an audit log.
 * 2. When a medical imaging system must comply with regulatory standards by confirming that radiology images are digitally signed before archival, the code can batch‑process the files and flag unsigned or altered images.
 * 3. When a cloud‑based photo‑sharing service wants to detect unauthorized modifications to user‑uploaded JPEG or PNG files, it can run this routine to validate signatures and write discrepancies to a report.
 * 4. When a legal firm requires proof that evidence images remain authentic throughout a case, the script can automatically check each raster image’s signature against a known password and document any failures.
 * 5. When an enterprise content‑management platform needs to audit the integrity of stored product images during nightly maintenance, this code can scan the directory, verify signatures, and generate an audit file for review.
 */
