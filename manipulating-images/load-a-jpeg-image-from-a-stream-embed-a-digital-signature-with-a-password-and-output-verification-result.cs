// HOW-TO: Embed and Verify Password Protected Digital Signature in JPEG with C# (Aspose.Imaging for .NET)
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
            // Hardcoded paths
            string inputPath = "input.jpg";
            string outputPath = "signed.jpg";
            string password = "SecretPwd";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            // Load JPEG image from a stream
            using (FileStream fs = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            using (Image img = Image.Load(fs))
            {
                // Cast to RasterImage to access digital signature methods
                if (img is RasterImage rasterImg)
                {
                    // Embed digital signature
                    rasterImg.EmbedDigitalSignature(password);

                    // Save the signed image
                    rasterImg.Save(outputPath);

                    // Verify the signature
                    bool isSigned = rasterImg.IsDigitalSigned(password);
                    Console.WriteLine($"Is digital signed: {isSigned}");
                }
                else
                {
                    Console.Error.WriteLine("Loaded image is not a raster image.");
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
 * 1. When you need to guarantee the authenticity of a JPEG photo before delivering it to a client, you can embed a password‑protected digital signature and later verify it in C#.
 * 2. When a medical imaging system stores patient scans as JPEG files and must ensure they have not been altered, you can sign and validate the images using a secret password.
 * 3. When a scanned legal document is saved as a JPEG and requires a tamper‑evident seal, developers can embed a digital signature and programmatically check its validity.
 * 4. When an e‑commerce platform generates product photos and wants to protect them from unauthorized modifications, it can sign each JPEG with a password and verify the signature during upload.
 * 5. When a cloud backup service archives JPEG images and needs to confirm their integrity after retrieval, it can embed a password‑protected signature and validate it on restore.
 */
