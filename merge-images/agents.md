---
name: merge-images
description: C# examples for Merge Images using Aspose.Imaging for .NET
language: csharp
framework: net9.0
parent: ../agents.md
---

# AGENTS - Merge Images

## Persona

You are a C# developer specializing in image processing using Aspose.Imaging for .NET,
working within the **Merge Images** category.
This folder contains standalone C# examples for Merge Images operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Required Namespaces

- `using System;` (40/135 files)
- `using System.IO;` (40/135 files)
- `using Aspose.Imaging;` (40/135 files) ← category-specific
- `using Aspose.Imaging.ImageOptions;` (40/135 files) ← category-specific
- `using System.Collections.Generic;` (37/135 files)
- `using Aspose.Imaging.Sources;` (36/135 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Jpeg;` (32/135 files) ← category-specific
- `using System.Linq;` (30/135 files)
- `using Aspose.Imaging.FileFormats.Pdf;` (7/135 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Png;` (4/135 files) ← category-specific
- `using System.Threading;` (1/135 files)
- `using System.Threading.Tasks;` (1/135 files)
- `using Aspose.Imaging.Brushes;` (1/135 files) ← category-specific

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [load-multiple-jpeg-files-from-a-directory-and-merge-them-horizontally-into-a-single-jpeg-image.cs](./load-multiple-jpeg-files-from-a-directory-and-merge-them-horizontally-into-a-single-jpeg-image.cs) | `JpegImage`, `JpegOptions`, `RasterImage` | Load multiple JPEG files from a directory and merge them horizontally into a sin... |
| [load-several-jpeg-pictures-arrange-them-vertically-and-save-the-combined-result-as-a-jpeg-file.cs](./load-several-jpeg-pictures-arrange-them-vertically-and-save-the-combined-result-as-a-jpeg-file.cs) | `JpegImage`, `JpegOptions`, `RasterImage` | Load several JPEG pictures, arrange them vertically, and save the combined resul... |
| [combine-a-set-of-jpeg-images-horizontally-and-output-the-merged-picture-as-a-pdf-document.cs](./combine-a-set-of-jpeg-images-horizontally-and-output-the-merged-picture-as-a-pdf-document.cs) | `JpegOptions`, `PdfOptions`, `RasterImage` | Combine a set of JPEG images horizontally and output the merged picture as a PDF... |
| [merge-multiple-jpeg-files-side-by-side-and-store-the-final-composition-in-png-format.cs](./merge-multiple-jpeg-files-side-by-side-and-store-the-final-composition-in-png-format.cs) | `PngOptions`, `RasterImage` | Merge multiple JPEG files side by side and store the final composition in PNG fo... |
| [resize-each-input-jpeg-to-a-uniform-width-before-performing-a-horizontal-merge-and-saving-as-jpeg.cs](./resize-each-input-jpeg-to-a-uniform-width-before-performing-a-horizontal-merge-and-saving-as-jpeg.cs) | `JpegImage`, `JpegOptions`, `RasterImage` | Resize each input JPEG to a uniform width before performing a horizontal merge a... |
| [rotate-every-jpeg-image-ninety-degrees-clockwise-then-merge-them-vertically-and-save-as-jpeg.cs](./rotate-every-jpeg-image-ninety-degrees-clockwise-then-merge-them-vertically-and-save-as-jpeg.cs) | `JpegImage`, `JpegOptions` | Rotate every JPEG image ninety degrees clockwise, then merge them vertically and... |
| [flip-each-jpeg-image-horizontally-compose-them-in-a-horizontal-layout-and-export-the-result-as-png.cs](./flip-each-jpeg-image-horizontally-compose-them-in-a-horizontal-layout-and-export-the-result-as-png.cs) | `PngOptions`, `RasterImage` | Flip each JPEG image horizontally, compose them in a horizontal layout, and expo... |
| [crop-all-jpeg-pictures-to-a-central-square-region-merge-them-vertically-and-write-the-output-as-pdf.cs](./crop-all-jpeg-pictures-to-a-central-square-region-merge-them-vertically-and-write-the-output-as-pdf.cs) | `JpegImage`, `JpegOptions`, `PdfOptions` | Crop all JPEG pictures to a central square region, merge them vertically, and wr... |
| [apply-a-uniform-background-color-to-the-canvas-before-merging-jpeg-images-horizontally-and-saving-as-jpeg.cs](./apply-a-uniform-background-color-to-the-canvas-before-merging-jpeg-images-horizontally-and-saving-as-jpeg.cs) | `Graphics`, `JpegImage`, `JpegOptions` | Apply a uniform background color to the canvas before merging JPEG images horizo... |
| [set-the-output-dpi-to-300-when-merging-jpeg-files-horizontally-and-saving-the-result-as-pdf.cs](./set-the-output-dpi-to-300-when-merging-jpeg-files-horizontally-and-saving-the-result-as-pdf.cs) | `JpegOptions`, `PdfOptions`, `RasterImage` | Set the output DPI to 300 when merging JPEG files horizontally and saving the re... |
| [specify-jpeg-quality-level-of-85-while-merging-images-vertically-and-storing-the-final-file-as-jpeg.cs](./specify-jpeg-quality-level-of-85-while-merging-images-vertically-and-storing-the-final-file-as-jpeg.cs) | `JpegImage`, `JpegOptions`, `RasterImage` | Specify JPEG quality level of 85 while merging images vertically and storing the... |
| [use-imageloadoptions-to-limit-memory-usage-while-loading-jpeg-files-for-a-horizontal-merge.cs](./use-imageloadoptions-to-limit-memory-usage-while-loading-jpeg-files-for-a-horizontal-merge.cs) | `JpegImage`, `JpegOptions`, `LoadOptions` | Use ImageLoadOptions to limit memory usage while loading JPEG files for a horizo... |
| [create-a-memory-stream-merge-jpeg-images-horizontally-and-write-the-combined-output-directly-to-the-stream.cs](./create-a-memory-stream-merge-jpeg-images-horizontally-and-write-the-combined-output-directly-to-the-stream.cs) | `JpegImage`, `JpegOptions`, `RasterImage` | Create a memory stream, merge JPEG images horizontally, and write the combined o... |
| [read-jpeg-images-from-a-network-stream-merge-them-vertically-and-send-the-resulting-jpeg-back.cs](./read-jpeg-images-from-a-network-stream-merge-them-vertically-and-send-the-resulting-jpeg-back.cs) | `JpegImage`, `JpegOptions`, `RasterImage` | Read JPEG images from a network stream, merge them vertically, and send the resu... |
| [process-a-batch-of-jpeg-folders-merging-each-folder-s-images-horizontally-into-separate-pdf-files.cs](./process-a-batch-of-jpeg-folders-merging-each-folder-s-images-horizontally-into-separate-pdf-files.cs) | `JpegImage`, `JpegOptions`, `PdfOptions` | Process a batch of JPEG folders, merging each folder's images horizontally into ... |
| [implement-parallel-loading-of-jpeg-files-then-merge-them-vertically-and-save-the-composition-as-png.cs](./implement-parallel-loading-of-jpeg-files-then-merge-them-vertically-and-save-the-composition-as-png.cs) | `PngOptions`, `RasterImage` | Implement parallel loading of JPEG files, then merge them vertically and save th... |
| [use-a-cancellation-token-to-abort-a-long-running-horizontal-jpeg-merge-operation-when-requested.cs](./use-a-cancellation-token-to-abort-a-long-running-horizontal-jpeg-merge-operation-when-requested.cs) | `JpegImage`, `JpegOptions`, `RasterImage` | Use a cancellation token to abort a long-running horizontal JPEG merge operation... |
| [log-progress-percentage-after-each-jpeg-image-is-added-to-the-canvas-during-a-vertical-merge.cs](./log-progress-percentage-after-each-jpeg-image-is-added-to-the-canvas-during-a-vertical-merge.cs) | `JpegImage`, `JpegOptions`, `RasterImage` | Log progress percentage after each JPEG image is added to the canvas during a ve... |
| [wrap-image-loading-and-merging-code-in-try-catch-blocks-to-handle-file-access-exceptions-gracefully.cs](./wrap-image-loading-and-merging-code-in-try-catch-blocks-to-handle-file-access-exceptions-gracefully.cs) | `PngOptions`, `RasterImage` | Wrap image loading and merging code in try‑catch blocks to handle file‑access ex... |
| [employ-using-statements-to-ensure-all-image-objects-are-disposed-after-completing-a-jpeg-to-png-merge.cs](./employ-using-statements-to-ensure-all-image-objects-are-disposed-after-completing-a-jpeg-to-png-merge.cs) | `PngOptions`, `RasterImage` | Employ using statements to ensure all Image objects are disposed after completin... |
| [generate-output-filenames-by-appending-a-timestamp-to-the-original-jpeg-name-for-each-merged-result.cs](./generate-output-filenames-by-appending-a-timestamp-to-the-original-jpeg-name-for-each-merged-result.cs) | `JpegImage`, `JpegOptions`, `RasterImage` | Generate output filenames by appending a timestamp to the original JPEG name for... |
| [save-merged-jpeg-images-to-a-temporary-folder-then-move-them-to-the-final-destination-after-verification.cs](./save-merged-jpeg-images-to-a-temporary-folder-then-move-them-to-the-final-destination-after-verification.cs) | `JpegImage`, `JpegOptions`, `RasterImage` | Save merged JPEG images to a temporary folder, then move them to the final desti... |
| [configure-pdfoptions-to-use-a4-page-size-when-saving-a-horizontally-merged-jpeg-collection-as-pdf.cs](./configure-pdfoptions-to-use-a4-page-size-when-saving-a-horizontally-merged-jpeg-collection-as-pdf.cs) | `JpegImage`, `JpegOptions`, `PdfOptions` | Configure PdfOptions to use A4 page size when saving a horizontally merged JPEG ... |
| [enable-png-interlacing-in-pngoptions-while-merging-jpeg-images-horizontally-and-saving-the-output-as-png.cs](./enable-png-interlacing-in-pngoptions-while-merging-jpeg-images-horizontally-and-saving-the-output-as-png.cs) | `PngOptions`, `RasterImage` | Enable PNG interlacing in PngOptions while merging JPEG images horizontally and ... |
| [set-jpeg-subsampling-to-4-2-0-in-jpegoptions-during-a-vertical-merge-to-reduce-file-size.cs](./set-jpeg-subsampling-to-4-2-0-in-jpegoptions-during-a-vertical-merge-to-reduce-file-size.cs) | `JpegImage`, `JpegOptions`, `RasterImage` | Set JPEG subsampling to 4:2:0 in JpegOptions during a vertical merge to reduce f... |
| [apply-a-grayscale-color-conversion-to-each-jpeg-before-merging-them-horizontally-and-exporting-as-pdf.cs](./apply-a-grayscale-color-conversion-to-each-jpeg-before-merging-them-horizontally-and-exporting-as-pdf.cs) | `JpegImage`, `JpegOptions`, `PdfOptions` | Apply a grayscale color conversion to each JPEG before merging them horizontally... |
| [convert-each-jpeg-to-cmyk-color-space-prior-to-a-vertical-merge-and-save-the-result-as-jpeg.cs](./convert-each-jpeg-to-cmyk-color-space-prior-to-a-vertical-merge-and-save-the-result-as-jpeg.cs) | `JpegImage`, `JpegOptions`, `RasterImage` | Convert each JPEG to CMYK color space prior to a vertical merge and save the res... |
| [add-a-semi-transparent-watermark-text-to-the-merged-image-after-completing-a-horizontal-jpeg-merge.cs](./add-a-semi-transparent-watermark-text-to-the-merged-image-after-completing-a-horizontal-jpeg-merge.cs) | `Graphics`, `JpegImage`, `JpegOptions` | Add a semi‑transparent watermark text to the merged image after completing a hor... |
| [overlay-a-logo-png-on-the-bottom-right-corner-of-the-merged-jpeg-image-before-saving-as-png.cs](./overlay-a-logo-png-on-the-bottom-right-corner-of-the-merged-jpeg-image-before-saving-as-png.cs) | `PngOptions`, `RasterImage` | Overlay a logo PNG on the bottom‑right corner of the merged JPEG image before sa... |
| [insert-a-10-pixel-padding-between-each-jpeg-image-during-a-vertical-merge-to-improve-visual-separation.cs](./insert-a-10-pixel-padding-between-each-jpeg-image-during-a-vertical-merge-to-improve-visual-separation.cs) | `JpegImage`, `JpegOptions`, `RasterImage` | Insert a 10‑pixel padding between each JPEG image during a vertical merge to imp... |
| *...and 105 more files* | | [View all](https://github.com/aspose-imaging/agentic-net-examples/tree/26.11.0/merge-images) |

## Category Statistics
- Total examples: 135
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `ApngImage`
- `ApngOptions`
- `BigTiffImage`
- `BigTiffOptions`
- `BmpOptions`
- `CmxImage`
- `DicomImage`
- `DicomOptions`
- `DjvuImage`
- `EmfOptions`
- `EmfRasterizationOptions`
- `GifImage`
- `GifOptions`
- `Graphics`
- `IcoImage`
- `IcoOptions`
- `Jpeg2000Image`
- `Jpeg2000Options`
- `JpegImage`
- `JpegLoadOptions`
- `JpegOptions`
- `LoadOptions`
- `OdgRasterizationOptions`
- `OtgRasterizationOptions`
- `PdfCoreOptions`
- `PdfOptions`
- `PngOptions`
- `PsdOptions`
- `RasterImage`
- `SolidBrush`
- `SvgImage`
- `SvgOptions`
- `SvgRasterizationOptions`
- `TgaOptions`
- `TiffFrame`
- `TiffImage`
- `TiffOptions`
- `VectorRasterizationOptions`
- `WebPImage`
- `WebPOptions`
- `WmfOptions`
- `WmfRasterizationOptions`

## Failed Tasks

All tasks passed ✅



## Use Cases
- When you need to stitch several landscape photos into one wide‑format picture and brand it with a faint logo, the **horizontal JPEG merge with semi transparent watermark** example shows how to concatenate the images side‑by‑side and overlay a semi‑transparent watermark in a single pass.  
- If you must place copyright or promotional text directly on a merged picture, the **add watermark text to merged JPEG image** snippet demonstrates drawing text with Aspose.Imaging brushes after the horizontal merge is complete.  
- For creating a PDF catalog where each JPEG is first converted to TGA to retain full color fidelity, the **combine multiple JPG files into a PDF using TGA conversion** sample walks you through loading a JPEG, saving it as TGA, and then assembling the TGA files into a PDF document.  
- When the source images contain vector‑like line art and you want the final PDF to preserve that fidelity, the **merge JPG images into PDF via EMF preserving vector fidelity** code converts each JPEG to EMF before adding them to the PDF, ensuring sharp vector rendering.  
- If you are building a PNG collage from several JPEGs but still need to control the JPEG compression quality used during the merge, the **merge JPG images into PNG applying JPEG compression settings** example shows how to apply specific JPEG compression options while merging and then output the result as a PNG file.

## Related Categories
The techniques used for merging and converting images often overlap with the **[Conversion](../conversion/)** examples, where you can see how to change file formats before or after a merge.  
If you need to preserve vector data during a merge, the **[Converting WMF and EMF](../converting-wmf-and-emf/)** category provides deeper insight into handling EMF/WMF streams, complementing the EMF‑based PDF workflow shown here.  
For post‑merge enhancements such as applying artistic effects or color adjustments, explore the **[Image And Photo Filters](../image-and-photo-filters/)** collection, which offers ready‑to‑use filter pipelines that can be chained after a merge operation.


## Operations Covered
- Add semi‑transparent watermark text to a merged JPEG  
- Merge multiple JPEG images horizontally into one image  
- Merge multiple JPEG images vertically while preserving order  
- Convert JPEG images to TGA format for intermediate processing  
- Convert JPEG images to EMF format to retain vector fidelity  
- Convert JPEG images to PDF via intermediate TGA conversion  
- Convert JPEG images to PDF via intermediate EMF conversion  
- Combine JPEG images into a single PNG while applying JPEG compression settings

## Supported Formats
- **JPEG** – source images and final merged JPEG files  
- **PNG** – output image when merging JPEGs with custom compression  
- **PDF** – final document created from converted JPEGs (via TGA or EMF)  
- **TGA** – temporary format used when converting JPEGs before PDF creation  
- **EMF** – temporary vector format used when converting JPEGs before PDF creation  
- **SVGZ** – mentioned as an alternative vector format for PDF conversion

## API Classes Used
- `Image` — base class for loading and saving images of any supported format.  
- `RasterImage` — concrete image type used for raster‑based formats such as JPEG.  
- `JpegOptions` — specifies JPEG‑specific save settings (e.g., quality, compression).  
- `PngOptions` — specifies PNG‑specific save settings for the output image.  
- `FileCreateSource` — represents a file‑based data source used when creating new images.  
- `Aspose.Imaging.FileFormats.Tga.TgaImage` — class representing TGA images for intermediate conversion.  
- `Aspose.Imaging.FileFormats.Emf.EmfImage` — class representing EMF images for vector‑preserving conversion.  
- `ImageOptions` — base class for all format‑specific option classes.


## Get Started

Ready to try Merge Images conversions on your own files with Aspose.Imaging for .NET?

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

### Q: What exception is caught when adding a semi‑transparent watermark to a horizontally merged JPEG using Aspose.Imaging in C#?  
The sample wraps the whole operation in a `try { … } catch (Exception ex)` block, so any error during loading, merging, or drawing the watermark is caught as a generic `Exception`. Inspect `ex.Message` to determine the specific cause. → See: [add-a-semi-transparent-watermark-text-to-the-merged-image-after-completing-a-horizontal-jpeg-merge.cs](./add-a-semi-transparent-watermark-text-to-the-merged-image-after-completing-a-horizontal-jpeg-merge.cs)

### Q: How can I handle errors when combining JPEG images horizontally and saving the merged picture as a PDF with Aspose.Imaging for .NET?  
The code uses a `try { … } catch (Exception ex)` around the merge and `PdfOptions` save, catching any runtime exception (e.g., unsupported image size). Use the caught `ex` to log or re‑throw as needed. → See: [combine-a-set-of-jpeg-images-horizontally-and-output-the-merged-picture-as-a-pdf-document.cs](./combine-a-set-of-jpeg-images-horizontally-and-output-the-merged-picture-as-a-pdf-document.cs)

### Q: Why does the Aspose.Imaging example convert JPEGs to BMP before merging them into a single JPEG output?  
Converting to BMP provides an uncompressed intermediate that preserves full pixel data, ensuring a lossless merge before the final JPEG compression step. The code uses `BmpOptions` for the intermediate files and `JpegOptions` for the final output. → See: [programmatically-combine-multiple-jpeg-files-into-a-single-jpeg-output-by-converting-and-merging-through-bmp-format.cs](./programmatically-combine-multiple-jpeg-files-into-a-single-jpeg-output-by-converting-and-merging-through-bmp-format.cs)

### Q: How do I generate an ICO file from several JPEGs merged into a single PNG using Aspose.Imaging in C#?  
First merge the JPEGs into a PNG with `PngOptions`, then load that PNG and save it as an ICO using `IcoOptions`. The sample demonstrates this two‑step process. → See: [combine-one-or-more-jpg-images-into-a-single-png-file-and-generate-an-ico-file-from-the-result.cs](./combine-one-or-more-jpg-images-into-a-single-png-file-and-generate-an-ico-file-from-the-result.cs)

### Q: Which Aspose.Imaging classes are used to create a side‑by‑side APNG from multiple images in C#?  
The example loads each source image, uses `ImageProcessor.Mutate` to place them side by side, and saves the result with `ApngOptions`. Key classes: `Image`, `ImageOptions`, and `ApngOptions`. → See: [create-programmatically-a-side-by-side-composition-of-images-and-output-the-result-in-apng-format.cs](./create-programmatically-a-side-by-side-composition-of-images-and-output-the-result-in-apng-format.cs)

<!-- AUTOGENERATED:START -->
Updated: 2026-12-15 | Run: `20261215_100157` | Examples: 135
<!-- AUTOGENERATED:END -->