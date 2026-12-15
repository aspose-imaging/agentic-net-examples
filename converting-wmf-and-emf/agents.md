---
name: converting-wmf-and-emf
description: C# examples for Converting WMF and EMF using Aspose.Imaging for .NET
language: csharp
framework: net9.0
parent: ../agents.md
---

# AGENTS - Converting WMF and EMF

## Persona

You are a C# developer specializing in image processing using Aspose.Imaging for .NET,
working within the **Converting WMF and EMF** category.
This folder contains standalone C# examples for Converting WMF and EMF operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Required Namespaces

- `using System;` (29/29 files)
- `using System.IO;` (29/29 files)
- `using Aspose.Imaging;` (29/29 files) ← category-specific
- `using Aspose.Imaging.ImageOptions;` (27/29 files) ← category-specific
- `using Aspose.Imaging.Sources;` (5/29 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Png;` (5/29 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Tiff.Enums;` (4/29 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Jpeg;` (4/29 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Wmf;` (3/29 files) ← category-specific
- `using System.Net.Http;` (2/29 files)
- `using Aspose.Imaging.FileFormats.Emf;` (2/29 files) ← category-specific
- `using System.Threading.Tasks;` (2/29 files)
- `using System.IO.Compression;` (1/29 files)
- `using System.Drawing.Drawing2D;` (1/29 files)
- `using System.Drawing.Text;` (1/29 files)
- `using Aspose.Imaging.FileFormats.Bmp;` (1/29 files) ← category-specific

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [load-a-wmf-file-from-disk-and-save-it-as-a-high-resolution-png-image.cs](./load-a-wmf-file-from-disk-and-save-it-as-a-high-resolution-png-image.cs) | `PngOptions`, `WmfRasterizationOptions` | Load a WMF file from disk and save it as a high‑resolution PNG image. |
| [load-an-emf-image-from-a-memory-stream-and-export-it-to-tiff-with-lzw-compression.cs](./load-an-emf-image-from-a-memory-stream-and-export-it-to-tiff-with-lzw-compression.cs) | `TiffOptions` | Load an EMF image from a memory stream and export it to TIFF with LZW compressio... |
| [load-wmf-from-a-url-stream-and-save-it-directly-to-a-byte-array-in-bmp-format.cs](./load-wmf-from-a-url-stream-and-save-it-directly-to-a-byte-array-in-bmp-format.cs) | `BmpOptions` | Load WMF from a URL stream and save it directly to a byte array in BMP format. |
| [load-wmf-from-a-compressed-zip-archive-and-convert-each-entry-to-bmp-format.cs](./load-wmf-from-a-compressed-zip-archive-and-convert-each-entry-to-bmp-format.cs) |  | Load WMF from a compressed zip archive and convert each entry to BMP format. |
| [load-emf-from-a-network-stream-convert-to-png-and-write-output-directly-to-response-stream.cs](./load-emf-from-a-network-stream-convert-to-png-and-write-output-directly-to-response-stream.cs) | `PngOptions` | Load EMF from a network stream, convert to PNG, and write output directly to res... |
| [convert-wmf-to-png-while-preserving-metadata-such-as-author-and-creation-date.cs](./convert-wmf-to-png-while-preserving-metadata-such-as-author-and-creation-date.cs) | `PngOptions` | Convert WMF to PNG while preserving metadata such as author and creation date. |
| [convert-wmf-to-png-with-transparent-background-ensuring-the-alpha-channel-is-retained.cs](./convert-wmf-to-png-with-transparent-background-ensuring-the-alpha-channel-is-retained.cs) | `PngOptions`, `WmfRasterizationOptions` | Convert WMF to PNG with transparent background, ensuring the alpha channel is re... |
| [convert-a-wmf-file-to-png-and-apply-a-custom-scaling-factor-of-0-5-during-rasterization.cs](./convert-a-wmf-file-to-png-and-apply-a-custom-scaling-factor-of-0-5-during-rasterization.cs) | `PngOptions`, `WmfRasterizationOptions` | Convert a WMF file to PNG and apply a custom scaling factor of 0.5 during raster... |
| [resize-a-wmf-image-during-conversion-to-png-setting-width-and-height-to-800-pixels-each.cs](./resize-a-wmf-image-during-conversion-to-png-setting-width-and-height-to-800-pixels-each.cs) | `PngOptions`, `WmfRasterizationOptions` | Resize a WMF image during conversion to PNG, setting width and height to 800 pix... |
| [set-dpi-to-300-when-rasterizing-wmf-to-jpeg-to-improve-print-quality.cs](./set-dpi-to-300-when-rasterizing-wmf-to-jpeg-to-improve-print-quality.cs) | `JpegOptions`, `WmfRasterizationOptions` | Set DPI to 300 when rasterizing WMF to JPEG to improve print quality. |
| [convert-wmf-to-jpeg-with-progressive-encoding-to-enable-incremental-loading-in-browsers.cs](./convert-wmf-to-jpeg-with-progressive-encoding-to-enable-incremental-loading-in-browsers.cs) | `JpegOptions` | Convert WMF to JPEG with progressive encoding to enable incremental loading in b... |
| [convert-wmf-to-pdf-embedding-the-vector-data-to-retain-scalability-in-the-resulting-document.cs](./convert-wmf-to-pdf-embedding-the-vector-data-to-retain-scalability-in-the-resulting-document.cs) | `PdfOptions` | Convert WMF to PDF, embedding the vector data to retain scalability in the resul... |
| [convert-wmf-to-bmp-with-24-bit-color-depth-to-ensure-full-color-representation.cs](./convert-wmf-to-bmp-with-24-bit-color-depth-to-ensure-full-color-representation.cs) | `BmpOptions` | Convert WMF to BMP with 24‑bit color depth to ensure full color representation. |
| [convert-emf-to-png-using-anti-aliasing-to-smooth-edges-and-improve-visual-fidelity.cs](./convert-emf-to-png-using-anti-aliasing-to-smooth-edges-and-improve-visual-fidelity.cs) | `PngOptions`, `VectorRasterizationOptions` | Convert EMF to PNG using anti‑aliasing to smooth edges and improve visual fideli... |
| [convert-emf-to-png-and-embed-icc-color-profile-for-consistent-display-across-devices.cs](./convert-emf-to-png-and-embed-icc-color-profile-for-consistent-display-across-devices.cs) | `PngOptions` | Convert EMF to PNG and embed ICC color profile for consistent display across dev... |
| [use-a-custom-color-profile-when-converting-emf-to-jpeg-to-maintain-color-accuracy.cs](./use-a-custom-color-profile-when-converting-emf-to-jpeg-to-maintain-color-accuracy.cs) | `JpegOptions` | Use a custom color profile when converting EMF to JPEG to maintain color accurac... |
| [export-emf-as-a-high-quality-jpeg-using-a-quality-setting-of-95-percent.cs](./export-emf-as-a-high-quality-jpeg-using-a-quality-setting-of-95-percent.cs) | `JpegOptions` | Export EMF as a high‑quality JPEG using a quality setting of 95 percent. |
| [apply-a-custom-background-color-when-converting-transparent-emf-files-to-jpeg-format.cs](./apply-a-custom-background-color-when-converting-transparent-emf-files-to-jpeg-format.cs) | `JpegOptions`, `VectorRasterizationOptions` | Apply a custom background color when converting transparent EMF files to JPEG fo... |
| [convert-emf-to-gif-with-a-limited-color-palette-of-256-colors.cs](./convert-emf-to-gif-with-a-limited-color-palette-of-256-colors.cs) | `GifOptions` | Convert EMF to GIF with a limited color palette of 256 colors. |
| [convert-emf-to-jpeg-and-embed-exif-metadata-for-camera-information.cs](./convert-emf-to-jpeg-and-embed-exif-metadata-for-camera-information.cs) | `JpegImage`, `JpegOptions` | Convert EMF to JPEG and embed EXIF metadata for camera information. |
| [apply-a-grayscale-filter-during-conversion-of-emf-to-bmp-to-produce-monochrome-output.cs](./apply-a-grayscale-filter-during-conversion-of-emf-to-bmp-to-produce-monochrome-output.cs) | `BmpOptions`, `Graphics`, `RasterImage` | Apply a grayscale filter during conversion of EMF to BMP to produce monochrome o... |
| [export-emf-to-tiff-using-ccitt-group-4-compression-for-black-and-white-images.cs](./export-emf-to-tiff-using-ccitt-group-4-compression-for-black-and-white-images.cs) | `TiffOptions`, `VectorRasterizationOptions` | Export EMF to TIFF using CCITT Group 4 compression for black‑and‑white images. |
| [batch-convert-emf-files-to-tiff-applying-lzw-compression-and-setting-resolution-to-150-dpi.cs](./batch-convert-emf-files-to-tiff-applying-lzw-compression-and-setting-resolution-to-150-dpi.cs) | `TiffOptions` | Batch convert EMF files to TIFF, applying LZW compression and setting resolution... |
| [batch-process-a-folder-of-wmf-files-converting-each-to-bmp-while-preserving-original-dimensions.cs](./batch-process-a-folder-of-wmf-files-converting-each-to-bmp-while-preserving-original-dimensions.cs) |  | Batch process a folder of WMF files, converting each to BMP while preserving ori... |
| [batch-convert-wmf-files-to-png-jpeg-and-bmp-in-a-single-operation-using-format-enumeration.cs](./batch-convert-wmf-files-to-png-jpeg-and-bmp-in-a-single-operation-using-format-enumeration.cs) | `BmpOptions`, `JpegOptions`, `PngOptions` | Batch convert WMF files to PNG, JPEG, and BMP in a single operation using format... |
| [perform-parallel-conversion-of-multiple-wmf-files-to-jpeg-using-parallel-foreach-for-speed.cs](./perform-parallel-conversion-of-multiple-wmf-files-to-jpeg-using-parallel-foreach-for-speed.cs) | `JpegOptions` | Perform parallel conversion of multiple WMF files to JPEG using Parallel.ForEach... |
| [perform-asynchronous-conversion-of-wmf-files-to-jpeg-using-a-task-based-programming-model.cs](./perform-asynchronous-conversion-of-wmf-files-to-jpeg-using-a-task-based-programming-model.cs) | `JpegOptions` | Perform asynchronous conversion of WMF files to JPEG using a Task‑based programm... |
| [convert-a-multi-page-emf-document-to-a-series-of-png-files-one-per-page.cs](./convert-a-multi-page-emf-document-to-a-series-of-png-files-one-per-page.cs) | `MultiPageOptions`, `PngOptions` | Convert a multi‑page EMF document to a series of PNG files, one per page. |
| [set-image-rotation-angle-to-90-degrees-while-converting-emf-to-png.cs](./set-image-rotation-angle-to-90-degrees-while-converting-emf-to-png.cs) | `PngOptions` | Set image rotation angle to 90 degrees while converting EMF to PNG. |

## Category Statistics
- Total examples: 29
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `BmpImage`
- `BmpOptions`
- `EmfImage`
- `EmfRasterizationOptions`
- `GifOptions`
- `Graphics`
- `JpegImage`
- `JpegOptions`
- `MultiPageOptions`
- `PdfOptions`
- `PngOptions`
- `RasterImage`
- `TiffOptions`
- `VectorRasterizationOptions`
- `WmfImage`
- `WmfRasterizationOptions`

## Failed Tasks

All tasks passed ✅



## Use Cases
- A desktop publishing tool needs to import legacy Windows Metafile (WMF) assets and export them as high‑resolution PNGs for web use, requiring reliable WMF → PNG conversion in C# with Aspose.Imaging.  
- An enterprise reporting system generates charts as EMF files and must batch‑convert them to PDF for archival, leveraging EMF → PDF conversion capabilities in a .NET environment.  
- A migration script for a legacy application extracts WMF icons from old resource files and converts them to SVG to support modern UI frameworks, using WMF conversion C# code.  
- A cloud‑based document processing service receives user‑uploaded EMF diagrams and needs to rasterize them to JPEG for thumbnail previews, employing Windows metafile conversion in dotnet.  
- A GIS application exports map overlays as EMF and requires automated conversion to TIFF for high‑precision printing, utilizing Aspose.Imaging’s EMF → TIFF conversion in C#.

## Related Categories  
The conversion utilities in this folder complement the **Image Format Conversion** examples, where you can see how to move between raster and vector formats beyond WMF and EMF. If you need to manipulate the visual content before conversion, the **Image Editing** category offers cropping, resizing, and color adjustments that can be applied to the metafile data. For scenarios that involve rendering WMF or EMF files onto other canvases, the **Graphics Rendering** examples demonstrate drawing metafiles onto PDFs or other image types, providing a natural next step after conversion. Together, these sections give a complete workflow for handling Windows metafiles in .NET applications.


## Operations Covered
- Convert transparent EMF to JPEG with custom background color  
- Convert EMF to grayscale BMP output  
- Batch convert EMF files to TIFF with LZW compression  
- Set image resolution to 150 DPI during TIFF conversion  
- Batch convert WMF files to PNG, JPEG, and BMP in one run  
- Preserve original dimensions while batch converting WMF to BMP  
- Export each page of a multi‑page EMF to separate PNG files  
- Apply a 0.5 scaling factor when rasterizing WMF to PNG

## Supported Formats
- **EMF** – source vector format used for conversion and page extraction  
- **WMF** – source vector format processed in batch operations  
- **JPEG** – target raster format when applying custom background color  
- **BMP** – target raster format for grayscale and size‑preserving conversions  
- **TIFF** – target raster format with LZW compression and DPI settings  
- **PNG** – target raster format for scaling and multi‑page export

## API Classes Used
- `Image` — core class for loading vector/raster images and invoking save operations.  
- `JpegOptions` — configures JPEG output parameters such as background color.  
- `BmpOptions` — configures BMP output, allowing settings like grayscale conversion.  
- `PngOptions` – configures PNG output, including scaling factor and other rasterization options.  
- `TiffOptions` – configures TIFF output, enabling compression type and resolution settings.  
- `TiffCompression` – enumeration that provides compression choices (e.g., LZW) for TIFF files.  
- `EmfImage` – represents an EMF document, used when loading or processing EMF files.  
- `FileSource` – represents a file‑based image source for loading images from disk.  
- `Image.Save` – method that writes the loaded image to a new format using the specified options.


## Get Started

Ready to try Converting Wmf And Emf conversions on your own files with Aspose.Imaging for .NET?

```bash
dotnet add package Aspose.Imaging
```

| Resource | Link |
|----------|------|
| 📖 Documentation | [docs.aspose.com/imaging/net](https://docs.aspose.com/imaging/net/) |
| 📦 NuGet Package | [www.nuget.org/packages/aspose.imaging](https://www.nuget.org/packages/aspose.imaging) |
| 🚀 Release Notes | [releases.aspose.com/imaging/net](https://releases.aspose.com/imaging/net/) |
| 🌐 Online Apps | [products.aspose.app/imaging/family](https://products.aspose.app/imaging/family/) |
| 🔑 Free Temporary License | [purchase.aspose.com/temporary-license](https://purchase.aspose.com/temporary-license) |
| 🤝 Consulting (paid implementation help) | [consulting.aspose.com](https://consulting.aspose.com/) |


## Developer Q&A

### Q: What exception should I expect when converting a transparent EMF to JPEG with a custom background color in C# using Aspose.Imaging?
Wrap the conversion code in a `try { … } catch (Exception ex)` block; any loading, rasterization, or saving errors will be caught as a generic `Exception`. The example demonstrates using `Image.Load`, setting `EmfRasterizationOptions.BackgroundColor`, and saving with `image.Save(outputPath, new JpegOptions())`. → See: [apply-a-custom-background-color-when-converting-transparent-emf-files-to-jpeg-format.cs](./apply-a-custom-background-color-when-converting-transparent-emf-files-to-jpeg-format.cs)

### Q: How do I apply LZW compression when batch‑converting EMF files to TIFF at 150 DPI with Aspose.Imaging for .NET?
Create a `TiffOptions` object, set `Compression = TiffCompression.Lzw` and `Resolution = new Resolution(150)`, then pass it to `image.Save(tiffPath, tiffOptions)` inside the batch loop. The code loads each EMF via `Image.Load` and saves it with the configured options. → See: [batch-convert-emf-files-to-tiff-applying-lzw-compression-and-setting-resolution-to-150-dpi.cs](./batch-convert-emf-files-to-tiff-applying-lzw-compression-and-setting-resolution-to-150-dpi.cs)

### Q: How can I preserve the original dimensions of WMF files when converting them to BMP in a folder using Aspose.Imaging?
Load each WMF with `Image.Load`, retrieve its `Width` and `Height`, and create a `Bitmap` of the same size before calling `bitmap.Save(bmpPath, new BmpOptions())`. The sample iterates through the directory and saves each image while keeping its original size. → See: [batch-process-a-folder-of-wmf-files-converting-each-to-bmp-while-preserving-original-dimensions.cs](./batch-process-a-folder-of-wmf-files-converting-each-to-bmp-while-preserving-original-dimensions.cs)

### Q: How do I rasterize a WMF to PNG at 50 % scale using Aspose.Imaging in C#?
Set `EmfRasterizationOptions.ScaleX = 0.5f` and `ScaleY = 0.5f` on the rasterization options, assign them to `PngOptions.VectorRasterizationOptions`, then call `image.Save(pngPath, pngOptions)`. This reduces both width and height by half during conversion. → See: [convert-a-wmf-file-to-png-and-apply-a-custom-scaling-factor-of-0-5-during-rasterization.cs](./convert-a-wmf-file-to-png-and-apply-a-custom-scaling-factor-of-0-5-during-rasterization.cs)

### Q: How can I load an EMF from a network stream and write the PNG output directly to an HTTP response stream with Aspose.Imaging?
Use `Image.Load(networkStream)` to read the EMF, configure `PngOptions` as needed, and call `image.Save(responseStream, pngOptions)` without intermediate files. The example wraps the whole process in a `try‑catch` to handle any `Exception`. → See: [load-emf-from-a-network-stream-convert-to-png-and-write-output-directly-to-response-stream.cs](./load-emf-from-a-network-stream-convert-to-png-and-write-output-directly-to-response-stream.cs)

<!-- AUTOGENERATED:START -->
Updated: 2026-12-15 | Run: `20261215_040421` | Examples: 29
<!-- AUTOGENERATED:END -->