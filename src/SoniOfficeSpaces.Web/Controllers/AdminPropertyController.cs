
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using SoniOfficeSpaces.Application.Interfaces;
using SoniOfficeSpaces.Application.Validators;
using SoniOfficeSpaces.Domain.Entities;
using SoniOfficeSpaces.Domain.Enums;

namespace SoniOfficeSpaces.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminPropertyController : Controller
{
    private const long MaxImageSize = 5 * 1024 * 1024;

    private const string UploadDirectoryName = "uploads";
    private const string PropertyImageDirectoryName = "properties";
    private const string PropertyImageUrlPrefix = "/uploads/properties/";

    private static readonly string[] AllowedImageExtensions =
    [
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    ];

    private readonly IPropertyRepository _propertyRepository;
    private readonly IWebHostEnvironment _environment;
    private readonly IValidator<SoniOfficeSpaces.Application.Models.CreatePropertyRequest>
        _propertyValidator;

    public AdminPropertyController(
        IPropertyRepository propertyRepository,
        IWebHostEnvironment environment,
        IValidator<SoniOfficeSpaces.Application.Models.CreatePropertyRequest>
            propertyValidator)
    {
        _propertyRepository = propertyRepository;
        _environment = environment;
        _propertyValidator = propertyValidator;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
    CancellationToken cancellationToken)
    {
        var properties = await _propertyRepository.GetAllAsync(
       cancellationToken);

        // Dynamic dashboard statistics
        var totalProperties = properties.Count;

        var availableProperties = properties.Count(
            p => p.IsAvailable);

        var unavailableProperties =
            totalProperties - availableProperties;

        // Latest 5 properties
        var recentProperties = properties
            .OrderByDescending(p => p.CreatedAt)
            .Take(5)
            .ToList();

        // Pass data to Dashboard View
        ViewData["TotalProperties"] = totalProperties;
        ViewData["AvailableProperties"] = availableProperties;
        ViewData["UnavailableProperties"] = unavailableProperties;
        ViewData["RecentProperties"] = recentProperties;

        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Properties(
        CancellationToken cancellationToken)
    {
        var properties = await _propertyRepository.GetAllAsync(
            cancellationToken);

        return View(properties);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(
            new SoniOfficeSpaces.Application.Models.CreatePropertyRequest());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Create(
        SoniOfficeSpaces.Application.Models.CreatePropertyRequest request,
        IFormFile? coverImage,
        CancellationToken cancellationToken)
    {
        var validationResult = await _propertyValidator.ValidateAsync(
            request,
            cancellationToken);

        AddValidationErrors(validationResult);

        if (coverImage is null || coverImage.Length == 0)
        {
            ModelState.AddModelError(
                "coverImage",
                "A property cover image is required.");
        }
        else
        {
            await ValidateCoverImageAsync(
                coverImage,
                cancellationToken);
        }

        if (!ModelState.IsValid)
        {
            return View(request);
        }

        var slugBase = Regex
            .Replace(
                request.Title.Trim().ToLowerInvariant(),
                @"[^a-z0-9]+",
                "-")
            .Trim('-');

        if (string.IsNullOrWhiteSpace(slugBase))
        {
            ModelState.AddModelError(
                nameof(request.Title),
                "Please enter a valid property title.");

            return View(request);
        }

        var webRoot = _environment.WebRootPath;

        if (string.IsNullOrWhiteSpace(webRoot))
        {
            ModelState.AddModelError(
                "coverImage",
                "Website upload directory is not configured.");

            return View(request);
        }

        var slug = $"{slugBase}-{Guid.NewGuid():N}";

        var property = new Property
        {
            Id = Guid.NewGuid(),
            Slug = slug,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Sector = request.Sector.Trim(),
            AddressLine = request.AddressLine?.Trim(),
            GoogleMapsUrl = request.GoogleMapsUrl?.Trim(),
            City = request.City.Trim(),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            FurnishingType = request.FurnishingType,
            AreaSqFt = request.AreaSqFt,
            SeatingCapacity = request.SeatingCapacity,
            PricePerMonth = request.PricePerMonth,
            MaintenanceCharges = request.MaintenanceCharges,
            SecurityDeposit = request.SecurityDeposit,
            MinLeaseMonths = request.MinLeaseMonths,
            IsAvailable = request.IsAvailable,
            IsFeatured = request.IsFeatured,
            DisplayOrder = request.DisplayOrder,
            CreatedAt = DateTime.UtcNow
        };

        string? physicalPath = null;

        try
        {
            var (imageUrl, savedPath) = await SaveCoverImageAsync(
                coverImage!,
                cancellationToken);

            physicalPath = savedPath;

            property.Media.Add(new PropertyMedia
            {
                Id = Guid.NewGuid(),
                PropertyId = property.Id,
                MediaType = MediaType.Image,
                MediaUrl = imageUrl,
                AltText = property.Title,
                SortOrder = 0,
                IsCoverImage = true,
                CreatedAt = DateTime.UtcNow,
                Property = property
            });

            await _propertyRepository.AddAsync(
                property,
                cancellationToken);
        }
        catch
        {
            TryDeleteFile(physicalPath);
            throw;
        }

        TempData["SuccessMessage"] =
            "Property and cover image created successfully.";

        return RedirectToAction(nameof(Properties));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(
        Guid id,
        CancellationToken cancellationToken)
    {
        var property = await _propertyRepository.GetByIdForUpdateAsync(
            id,
            cancellationToken);

        if (property is null)
        {
            return NotFound();
        }

        var request =
            new SoniOfficeSpaces.Application.Models.CreatePropertyRequest
            {
                Title = property.Title,
                Description = property.Description,
                Sector = property.Sector,
                AddressLine = property.AddressLine,
                GoogleMapsUrl = property.GoogleMapsUrl,
                City = property.City,
                Latitude = property.Latitude,
                Longitude = property.Longitude,
                FurnishingType = property.FurnishingType,
                AreaSqFt = property.AreaSqFt,
                SeatingCapacity = property.SeatingCapacity,
                PricePerMonth = property.PricePerMonth,
                MaintenanceCharges = property.MaintenanceCharges,
                SecurityDeposit = property.SecurityDeposit,
                MinLeaseMonths = property.MinLeaseMonths,
                IsAvailable = property.IsAvailable,
                IsFeatured = property.IsFeatured,
                DisplayOrder = property.DisplayOrder
            };

        return ReturnEditView(request, property);
    }

    // VIEW PROPERTY
    [HttpGet]
    public async Task<IActionResult> Details(
        Guid id,
        CancellationToken cancellationToken)
    {
        var property = await _propertyRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (property == null)
            return NotFound();

        return View(property);
    }

    // DELETE PROPERTY
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await _propertyRepository.SoftDeleteAsync(
            id,
            cancellationToken);

        if (!deleted)
        {
            TempData["ErrorMessage"] = "Property not found.";
            return RedirectToAction(nameof(Properties));
        }

        TempData["SuccessMessage"] = "Property deleted successfully.";

        return RedirectToAction(nameof(Properties));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Edit(
        Guid id,
        SoniOfficeSpaces.Application.Models.CreatePropertyRequest request,
        IFormFile? coverImage,
        CancellationToken cancellationToken)
    {
        var property = await _propertyRepository.GetByIdForUpdateAsync(
            id,
            cancellationToken);

        if (property is null)
        {
            return NotFound();
        }

        var validationResult = await _propertyValidator.ValidateAsync(
            request,
            cancellationToken);

        AddValidationErrors(validationResult);

        if (coverImage is { Length: > 0 })
        {
            await ValidateCoverImageAsync(
                coverImage,
                cancellationToken);
        }

        if (!ModelState.IsValid)
        {
            return ReturnEditView(request, property);
        }

        string? newImageUrl = null;
        string? newPhysicalPath = null;
        string? oldImageUrl = null;

        if (coverImage is { Length: > 0 })
        {
            if (string.IsNullOrWhiteSpace(_environment.WebRootPath))
            {
                ModelState.AddModelError(
                    "coverImage",
                    "Website upload directory is not configured.");

                return ReturnEditView(request, property);
            }

            var savedImage = await SaveCoverImageAsync(
                coverImage,
                cancellationToken);

            newImageUrl = savedImage.ImageUrl;
            newPhysicalPath = savedImage.PhysicalPath;
        }

        try
        {
            UpdatePropertyFields(property, request);

            if (newImageUrl is not null)
            {
                oldImageUrl = await UpdateCoverMediaAsync(
                    property,
                    newImageUrl,
                    cancellationToken);
            }

            await _propertyRepository.UpdateAsync(
                property,
                cancellationToken);
        }
        catch
        {
            TryDeleteFile(newPhysicalPath);
            throw;
        }

        // Only remove the previous image after the database save succeeds.
        TryDeleteOldCoverImage(oldImageUrl);

        TempData["SuccessMessage"] =
            "Property updated successfully.";

        return RedirectToAction(nameof(Properties));
    }

    private async Task ValidateCoverImageAsync(
        IFormFile coverImage,
        CancellationToken cancellationToken)
    {
        if (coverImage.Length > MaxImageSize)
        {
            ModelState.AddModelError(
                "coverImage",
                "Image size must not exceed 5 MB.");

            return;
        }

        var extension = Path.GetExtension(coverImage.FileName)
            .ToLowerInvariant();

        if (!AllowedImageExtensions.Contains(extension))
        {
            ModelState.AddModelError(
                "coverImage",
                "Only JPG, JPEG, PNG and WEBP images are allowed.");

            return;
        }

        await using var stream = coverImage.OpenReadStream();

        var header = new byte[12];

        var bytesRead = await stream.ReadAsync(
            header.AsMemory(),
            cancellationToken);

        var isJpeg =
            bytesRead >= 3 &&
            header[0] == 0xFF &&
            header[1] == 0xD8 &&
            header[2] == 0xFF;

        var isPng =
            bytesRead >= 8 &&
            header[0] == 0x89 &&
            header[1] == 0x50 &&
            header[2] == 0x4E &&
            header[3] == 0x47 &&
            header[4] == 0x0D &&
            header[5] == 0x0A &&
            header[6] == 0x1A &&
            header[7] == 0x0A;

        var isWebp =
            bytesRead >= 12 &&
            header[0] == (byte)'R' &&
            header[1] == (byte)'I' &&
            header[2] == (byte)'F' &&
            header[3] == (byte)'F' &&
            header[8] == (byte)'W' &&
            header[9] == (byte)'E' &&
            header[10] == (byte)'B' &&
            header[11] == (byte)'P';

        var validSignature =
            (extension is ".jpg" or ".jpeg") && isJpeg ||
            extension == ".png" && isPng ||
            extension == ".webp" && isWebp;

        if (!validSignature)
        {
            ModelState.AddModelError(
                "coverImage",
                "The uploaded file does not match a supported image format.");
        }
    }

    private async Task<(string ImageUrl, string PhysicalPath)>
        SaveCoverImageAsync(
            IFormFile coverImage,
            CancellationToken cancellationToken)
    {
        var webRoot = _environment.WebRootPath;

        if (string.IsNullOrWhiteSpace(webRoot))
        {
            throw new InvalidOperationException(
                "Website upload directory is not configured.");
        }

        var uploadDirectory = Path.Combine(
            webRoot,
            UploadDirectoryName,
            PropertyImageDirectoryName);

        Directory.CreateDirectory(uploadDirectory);

        var extension = Path.GetExtension(coverImage.FileName)
            .ToLowerInvariant();

        var fileName = $"{Guid.NewGuid():N}{extension}";

        var physicalPath = Path.Combine(
            uploadDirectory,
            fileName);

        var imageUrl = $"{PropertyImageUrlPrefix}{fileName}";

        try
        {
            await using var stream = new FileStream(
                physicalPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None);

            await coverImage.CopyToAsync(
                stream,
                cancellationToken);

            return (imageUrl, physicalPath);
        }
        catch
        {
            TryDeleteFile(physicalPath);
            throw;
        }
    }

    private static void UpdatePropertyFields(
        Property property,
        SoniOfficeSpaces.Application.Models.CreatePropertyRequest request)
    {
        property.Title = request.Title.Trim();
        property.Description = request.Description.Trim();
        property.Sector = request.Sector.Trim();
        property.AddressLine = request.AddressLine?.Trim();
        property.GoogleMapsUrl = request.GoogleMapsUrl?.Trim();
        property.City = request.City.Trim();
        property.Latitude = request.Latitude;
        property.Longitude = request.Longitude;
        property.FurnishingType = request.FurnishingType;
        property.AreaSqFt = request.AreaSqFt;
        property.SeatingCapacity = request.SeatingCapacity;
        property.PricePerMonth = request.PricePerMonth;
        property.MaintenanceCharges = request.MaintenanceCharges;
        property.SecurityDeposit = request.SecurityDeposit;
        property.MinLeaseMonths = request.MinLeaseMonths;
        property.IsAvailable = request.IsAvailable;
        property.IsFeatured = request.IsFeatured;
        property.DisplayOrder = request.DisplayOrder;
    }

    private async Task<string?> UpdateCoverMediaAsync(
        Property property,
        string newImageUrl,
        CancellationToken cancellationToken)
    {
        var coverMedia = property.Media
            .FirstOrDefault(media => media.IsCoverImage);

        if (coverMedia is not null)
        {
            var oldImageUrl = coverMedia.MediaUrl;

            coverMedia.MediaUrl = newImageUrl;
            coverMedia.MediaType = MediaType.Image;
            coverMedia.AltText = property.Title;

            return oldImageUrl;
        }

        var newCoverMedia = new PropertyMedia
        {
            Id = Guid.NewGuid(),
            PropertyId = property.Id,
            MediaType = MediaType.Image,
            MediaUrl = newImageUrl,
            AltText = property.Title,
            SortOrder = 0,
            IsCoverImage = true,
            CreatedAt = DateTime.UtcNow,
            Property = property
        };

        await _propertyRepository.AddMediaAsync(
            newCoverMedia,
            cancellationToken);

        return null;
    }

    private IActionResult ReturnEditView(
        SoniOfficeSpaces.Application.Models.CreatePropertyRequest request,
        Property property)
    {
        ViewBag.PropertyId = property.Id;

        ViewBag.CurrentCoverImage = property.Media
            .FirstOrDefault(media => media.IsCoverImage)?.MediaUrl;

        return View(nameof(Edit), request);
    }

    private void AddValidationErrors(
        FluentValidation.Results.ValidationResult validationResult)
    {
        foreach (var error in validationResult.Errors)
        {
            ModelState.AddModelError(
                error.PropertyName,
                error.ErrorMessage);
        }
    }

    private void TryDeleteOldCoverImage(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl) ||
            !imageUrl.StartsWith(
                PropertyImageUrlPrefix,
                StringComparison.Ordinal))
        {
            return;
        }

        var fileName = imageUrl[PropertyImageUrlPrefix.Length..];

        if (string.IsNullOrWhiteSpace(fileName) ||
            Path.GetFileName(fileName) != fileName ||
            string.IsNullOrWhiteSpace(_environment.WebRootPath))
        {
            return;
        }

        var physicalPath = Path.Combine(
            _environment.WebRootPath,
            UploadDirectoryName,
            PropertyImageDirectoryName,
            fileName);

        TryDeleteFile(physicalPath);
    }

    private static void TryDeleteFile(string? physicalPath)
    {
        if (string.IsNullOrWhiteSpace(physicalPath))
        {
            return;
        }

        try
        {
            if (System.IO.File.Exists(physicalPath))
            {
                System.IO.File.Delete(physicalPath);
            }
        }
        catch (IOException)
        {
            // File cleanup failure should not hide the original operation result.
        }
        catch (UnauthorizedAccessException)
        {
            // Log cleanup failures in the application's logging layer if required.
        }
    }
}
