---
name: convert-cdr
description: C# examples for Convert CDR using Aspose.Imaging for .NET
language: csharp
framework: net9.0
parent: ../agents.md
---

# AGENTS - Convert CDR

## Persona

You are a C# developer specializing in image processing using Aspose.Imaging for .NET,
working within the **Convert CDR** category.
This folder contains standalone C# examples for Convert CDR operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Required Namespaces

- `using System;` (30/30 files)
- `using System.IO;` (30/30 files)
- `using Aspose.Imaging;` (30/30 files) ← category-specific
- `using Aspose.Imaging.ImageOptions;` (30/30 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Cdr;` (6/30 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Pdf;` (5/30 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Psd;` (4/30 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Png;` (3/30 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Tiff.Enums;` (2/30 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Jpeg;` (2/30 files) ← category-specific
- `using System.Threading.Tasks;` (1/30 files)
- `using Aspose.Imaging.Sources;` (1/30 files) ← category-specific
- `using Aspose.Imaging.Exif;` (1/30 files) ← category-specific

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [load-a-single-page-cdr-file-and-save-it-as-a-high-quality-jpg-using-c.cs](./load-a-single-page-cdr-file-and-save-it-as-a-high-quality-jpg-using-c.cs) | `JpegOptions` | Load a single‑page CDR file and save it as a high‑quality JPG using C#. |
| [convert-a-single-page-cdr-file-to-png-while-preserving-transparency-with-a-c-snippet.cs](./convert-a-single-page-cdr-file-to-png-while-preserving-transparency-with-a-c-snippet.cs) | `PngOptions` | Convert a single‑page CDR file to PNG while preserving transparency with a C# sn... |
| [transform-a-single-page-cdr-document-into-a-pdf-embedding-vector-data-via-c-code.cs](./transform-a-single-page-cdr-document-into-a-pdf-embedding-vector-data-via-c-code.cs) | `PdfOptions` | Transform a single‑page CDR document into a PDF, embedding vector data via C# co... |
| [export-a-single-page-cdr-file-to-psd-format-maintaining-layers-using-c.cs](./export-a-single-page-cdr-file-to-psd-format-maintaining-layers-using-c.cs) | `PsdOptions`, `PsdVectorizationOptions`, `VectorRasterizationOptions` | Export a single‑page CDR file to PSD format, maintaining layers using C#. |
| [load-a-multi-page-cdr-file-and-generate-separate-pdf-pages-for-each-vector-page-in-c.cs](./load-a-multi-page-cdr-file-and-generate-separate-pdf-pages-for-each-vector-page-in-c.cs) | `MultiPageOptions`, `PdfOptions`, `VectorRasterizationOptions` | Load a multi‑page CDR file and generate separate PDF pages for each vector page ... |
| [convert-each-page-of-a-multi-page-cdr-document-into-individual-psd-files-preserving-color-depth-in-c.cs](./convert-each-page-of-a-multi-page-cdr-document-into-individual-psd-files-preserving-color-depth-in-c.cs) | `MultiPageOptions`, `PsdOptions`, `VectorRasterizationOptions` | Convert each page of a multi‑page CDR document into individual PSD files preserv... |
| [batch-convert-a-folder-of-cdr-files-to-jpg-images-with-default-settings-using-c.cs](./batch-convert-a-folder-of-cdr-files-to-jpg-images-with-default-settings-using-c.cs) | `JpegOptions` | Batch convert a folder of CDR files to JPG images with default settings using C#... |
| [batch-export-cdr-files-to-png-format-by-iterating-through-a-directory-with-c-loops.cs](./batch-export-cdr-files-to-png-format-by-iterating-through-a-directory-with-c-loops.cs) | `PngOptions` | Batch export CDR files to PNG format by iterating through a directory with C# lo... |
| [combine-multiple-cdr-documents-into-a-single-pdf-preserving-page-order-via-c.cs](./combine-multiple-cdr-documents-into-a-single-pdf-preserving-page-order-via-c.cs) | `PdfOptions` | Combine multiple CDR documents into a single PDF, preserving page order via C#. |
| [batch-transform-a-collection-of-cdr-files-into-separate-psd-files-retaining-original-layer-structure-in-c.cs](./batch-transform-a-collection-of-cdr-files-into-separate-psd-files-retaining-original-layer-structure-in-c.cs) | `PsdOptions`, `PsdVectorizationOptions`, `VectorRasterizationOptions` | Batch transform a collection of CDR files into separate PSD files, retaining ori... |
| [wrap-cdr-to-jpg-conversion-in-try-catch-blocks-to-log-runtime-exceptions-in-c.cs](./wrap-cdr-to-jpg-conversion-in-try-catch-blocks-to-log-runtime-exceptions-in-c.cs) | `JpegOptions` | Wrap CDR‑to‑JPG conversion in try‑catch blocks to log runtime exceptions in C#. |
| [verify-that-a-jpg-file-created-from-cdr-conversion-exists-and-has-non-zero-size-in-c.cs](./verify-that-a-jpg-file-created-from-cdr-conversion-exists-and-has-non-zero-size-in-c.cs) | `JpegOptions` | Verify that a JPG file created from CDR conversion exists and has non‑zero size ... |
| [set-jpeg-quality-to-90-before-saving-a-cdr-conversion-to-jpg-using-c-options.cs](./set-jpeg-quality-to-90-before-saving-a-cdr-conversion-to-jpg-using-c-options.cs) | `JpegOptions` | Set JPEG quality to 90 before saving a CDR conversion to JPG using C# options. |
| [adjust-png-compression-to-maximum-while-converting-a-cdr-file-to-png-in-c.cs](./adjust-png-compression-to-maximum-while-converting-a-cdr-file-to-png-in-c.cs) | `CdrImage`, `PngOptions` | Adjust PNG compression to maximum while converting a CDR file to PNG in C#. |
| [define-custom-pdf-page-size-a4-when-converting-a-multi-page-cdr-document-to-pdf-using-c.cs](./define-custom-pdf-page-size-a4-when-converting-a-multi-page-cdr-document-to-pdf-using-c.cs) | `PdfOptions`, `VectorRasterizationOptions` | Define custom PDF page size A4 when converting a multi‑page CDR document to PDF ... |
| [specify-16-bit-color-depth-for-psd-output-when-converting-a-cdr-file-to-psd-in-c.cs](./specify-16-bit-color-depth-for-psd-output-when-converting-a-cdr-file-to-psd-in-c.cs) | `PsdOptions` | Specify 16‑bit color depth for PSD output when converting a CDR file to PSD in C... |
| [convert-a-cdr-file-from-a-memory-stream-directly-to-jpg-without-intermediate-files-in-c.cs](./convert-a-cdr-file-from-a-memory-stream-directly-to-jpg-without-intermediate-files-in-c.cs) | `JpegOptions` | Convert a CDR file from a memory stream directly to JPG without intermediate fil... |
| [convert-a-cdr-file-from-a-byte-array-to-png-and-output-to-a-memory-stream-in-c.cs](./convert-a-cdr-file-from-a-byte-array-to-png-and-output-to-a-memory-stream-in-c.cs) | `PngOptions` | Convert a CDR file from a byte array to PNG and output to a memory stream in C#. |
| [use-asynchronous-methods-to-convert-a-cdr-file-to-pdf-improving-ui-responsiveness-in-c.cs](./use-asynchronous-methods-to-convert-a-cdr-file-to-pdf-improving-ui-responsiveness-in-c.cs) | `PdfOptions` | Use asynchronous methods to convert a CDR file to PDF, improving UI responsivene... |
| [implement-progress-reporting-while-batch-converting-cdr-files-to-jpg-updating-a-console-progress-bar-in-c.cs](./implement-progress-reporting-while-batch-converting-cdr-files-to-jpg-updating-a-console-progress-bar-in-c.cs) | `JpegOptions` | Implement progress reporting while batch converting CDR files to JPG, updating a... |
| [apply-a-custom-jpeg-encoder-setting-to-embed-exif-metadata-during-cdr-to-jpg-conversion-in-c.cs](./apply-a-custom-jpeg-encoder-setting-to-embed-exif-metadata-during-cdr-to-jpg-conversion-in-c.cs) | `CdrImage`, `JpegOptions` | Apply a custom JPEG encoder setting to embed EXIF metadata during CDR‑to‑JPG con... |
| [preserve-alpha-channel-when-converting-a-cdr-file-to-png-by-configuring-png-options-in-c.cs](./preserve-alpha-channel-when-converting-a-cdr-file-to-png-by-configuring-png-options-in-c.cs) | `PngOptions`, `RasterImage` | Preserve alpha channel when converting a CDR file to PNG by configuring PNG opti... |
| [generate-a-pdf-with-embedded-fonts-when-converting-a-cdr-file-to-pdf-using-c.cs](./generate-a-pdf-with-embedded-fonts-when-converting-a-cdr-file-to-pdf-using-c.cs) | `PdfOptions`, `VectorRasterizationOptions` | Generate a PDF with embedded fonts when converting a CDR file to PDF using C#. |
| [retain-layer-groups-when-exporting-a-cdr-file-to-psd-by-enabling-layer-preservation-in-c.cs](./retain-layer-groups-when-exporting-a-cdr-file-to-psd-by-enabling-layer-preservation-in-c.cs) | `PsdOptions`, `PsdVectorizationOptions`, `VectorRasterizationOptions` | Retain layer groups when exporting a CDR file to PSD by enabling layer preservat... |
| [resize-a-cdr-to-jpg-conversion-output-to-1024-768-pixels-during-saving-in-c.cs](./resize-a-cdr-to-jpg-conversion-output-to-1024-768-pixels-during-saving-in-c.cs) | `JpegOptions`, `VectorRasterizationOptions` | Resize a CDR‑to‑JPG conversion output to 1024×768 pixels during saving in C#. |
| [apply-lossless-compression-to-a-cdr-to-png-conversion-while-maintaining-original-dimensions-in-c.cs](./apply-lossless-compression-to-a-cdr-to-png-conversion-while-maintaining-original-dimensions-in-c.cs) | `PngOptions` | Apply lossless compression to a CDR‑to‑PNG conversion while maintaining original... |
| [set-pdf-version-to-1-7-for-compatibility-when-converting-a-cdr-file-to-pdf-in-c.cs](./set-pdf-version-to-1-7-for-compatibility-when-converting-a-cdr-file-to-pdf-in-c.cs) | `PdfOptions` | Set PDF version to 1.7 for compatibility when converting a CDR file to PDF in C#... |
| [set-psd-resolution-to-300-dpi-for-print-quality-when-converting-a-cdr-file-in-c.cs](./set-psd-resolution-to-300-dpi-for-print-quality-when-converting-a-cdr-file-in-c.cs) | `PsdOptions` | Set PSD resolution to 300 DPI for print quality when converting a CDR file in C#... |
| [ensure-fonts-are-embedded-in-the-pdf-output-when-converting-a-cdr-file-with-embedded-fonts-using-c.cs](./ensure-fonts-are-embedded-in-the-pdf-output-when-converting-a-cdr-file-with-embedded-fonts-using-c.cs) | `PdfOptions` | Ensure fonts are embedded in the PDF output when converting a CDR file with embe... |
| [batch-convert-cdr-files-to-jpg-naming-each-output-with-the-original-filename-plus-timestamp-in-c.cs](./batch-convert-cdr-files-to-jpg-naming-each-output-with-the-original-filename-plus-timestamp-in-c.cs) | `JpegOptions` | Batch convert CDR files to JPG, naming each output with the original filename pl... |

## Category Statistics
- Total examples: 30
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `CdrImage`
- `CdrLoadOptions`
- `CdrRasterizationOptions`
- `JpegImage`
- `JpegOptions`
- `LoadOptions`
- `MultiPageOptions`
- `PdfCoreOptions`
- `PdfOptions`
- `PngOptions`
- `PsdOptions`
- `PsdVectorizationOptions`
- `RasterImage`
- `VectorRasterizationOptions`

## Failed Tasks

All tasks passed ✅



## Use Cases
- When you need to shrink CorelDRAW files for web delivery, you can **convert CDR to PNG with maximum compression in C#** by setting `PngOptions.CompressionLevel` to the highest value, as shown in the “adjust‑png‑compression‑to‑maximum‑while‑converting‑a‑cdr‑file‑to‑png‑in‑c.cs” example.  
- If preserving every pixel is critical—such as for archival of design assets—you can perform a **CDR to PNG lossless compression using Aspose.Imaging C#** by using `PngOptions` with `CompressionLevel = 0` and disabling any color reduction, demonstrated in the “apply‑lossless‑compression‑to‑a‑cdr‑to‑png‑conversion‑while‑maintaining‑original‑dimensions‑in‑c.cs” snippet.  
- For automated pipelines that generate product thumbnails, the **batch convert CDR files to JPG with timestamped filenames in C#** pattern lets you iterate over a folder, convert each `.cdr` to `.jpg`, and append `DateTime.Now:yyyyMMddHHmmss` to the output name, as illustrated in the “batch‑convert‑cdr‑files‑to‑jpg‑naming‑each‑output‑with‑the‑original‑filename‑plus‑timestamp‑in‑c.cs” file.  
- When a design team needs to hand off layered artwork to Photoshop, the **convert CDR to PSD retaining original layer structure C#** approach uses `PsdOptions` and the `ExportLayers` flag to keep each CorelDRAW layer intact, which is the core of the “batch‑transform‑a‑collection‑of‑cdr‑files‑into‑separate‑psd‑files‑retaining‑original‑layer‑structure‑in‑c.cs” example.  
- If you are building a service that streams images directly to a client without touching the file system, you can **adjust PNG compression while converting CDR to PNG in C#** by loading the CDR into a `MemoryStream`, applying custom `PngOptions`, and returning the resulting stream, as demonstrated in the “convert‑a‑cdr‑file‑from‑a‑byte‑array‑to‑png‑and‑output‑to‑a‑memory‑stream‑in‑c.cs” code.

## Related Categories
The techniques for handling CorelDRAW files often overlap with other raster‑to‑raster conversions, so you may find the **[Convert Raster Image](../convert-raster-image/)** examples useful when you need to work with PNG or JPG files after the initial CDR conversion.  
If your workflow involves vector sources like SVG before reaching CDR, the **[Convert Svg To Raster Images](../convert-svg-to-raster-images/)** category shows how to rasterize SVGs with fine‑grained compression control, which can be combined with the CDR‑to‑PNG pipelines above.  
For scenarios where you need to embed the resulting images into PDFs or other document formats, the **[Working With Drawing Images](../working-with-drawing-images/)** section provides guidance on handling multi‑page drawings and preserving drawing metadata across formats.


## Operations Covered
- Convert CDR to PNG with maximum compression  
- Apply lossless PNG compression while keeping original dimensions  
- Preserve transparency when converting CDR to PNG  
- Convert CDR byte array to PNG and output to a memory stream  
- Batch convert multiple CDR files to JPEG with timestamped filenames  
- Batch convert CDR files to PSD while retaining original layer structure  
- Convert multi‑page CDR document to PDF with custom A4 page size

## Supported Formats
- **PNG** – target format for most conversion examples, with compression options.  
- **CDR** – source CorelDRAW format used in all conversion scenarios.  
- **JPEG** – used as the output format in the batch‑conversion example.  
- **PSD** – output format that preserves layer information from CDR files.  
- **PDF** – output format for multi‑page CDR documents with custom page size.

## API Classes Used
- `Image` — core class for loading a source image (`Image.Load`) and saving it in another format (`Image.Save`).  
- `PngOptions` — provides PNG‑specific save options such as compression level and transparency handling.  
- `JpegOptions` — supplies JPEG‑specific save options, used when converting CDR to JPEG.  
- `PsdOptions` — defines options for saving images as PSD files while preserving layers.  
- `PdfOptions` — allows configuration of PDF output, including custom page size (e.g., A4).  
- `FileFormatInfo` (via `Aspose.Imaging.FileFormats.*` namespaces) — gives access to format‑specific information needed for loading CDR files.  
- `MemoryStream` (from `System.IO`) — used to hold the PNG output when converting from a byte array without writing to disk.


## Developer Q&A

### Q: How can I convert a multi‑page CorelDRAW CDR document to a single PDF file using Aspose.Imaging in C#?  
Load the CDR with `Image.Load` and call `image.Save("output.pdf", new PdfOptions())`. → See: `define-custom-pdf-page-size-a4-when-converting-a-multi-page-cdr-document-to-pdf-using-c.cs`

### Q: How do I extract each page of a multi‑page CDR file and save them as separate PNG images with Aspose.Imaging in C#?  
Cast the loaded CDR to `ImageCollection`, iterate the pages, and use `page.Save($"{index}.png", new PngOptions())` for each. → See: `define-custom-pdf-page-size-a4-when-converting-a-multi-page-cdr-document-to-pdf-using-c.cs`

### Q: How can I convert a CDR file to a high‑quality JPEG (quality 100) using Aspose.Imaging in C#?  
Create a `JpegOptions` instance, set `Quality = 100`, and save the image with `image.Save("output.jpg", jpegOptions)`. → See: `set-jpeg-quality-to-90-before-saving-a-cdr-conversion-to-jpg-using-c-options.cs`

### Q: How do I resize a CDR image to specific dimensions while converting it to JPEG with Aspose.Imaging in C#?  
Apply `ResizeOptions` (or call `image.Resize`) to set the desired width and height, then save using `JpegOptions`. → See: `resize-a-cdr-to-jpg-conversion-output-to-1024-768-pixels-during-saving-in-c.cs`

### Q: How can I convert a CDR file stored in a byte array directly to a PNG memory stream using Aspose.Imaging in C#?  
Load the byte array with `Image.Load(byteArray)` and save to a `MemoryStream` via `image.Save(memoryStream, new PngOptions())`. → See: `convert-a-cdr-file-from-a-byte-array-to-png-and-output-to-a-memory-stream-in-c.cs`

<!-- AUTOGENERATED:START -->
Updated: 2026-12-15 | Run: `20261214_132558` | Examples: 30
<!-- AUTOGENERATED:END -->