using MediatR;
using Microsoft.AspNetCore.Hosting;
using System.Text.Json;
using y_box.Application.Interfaces;
using y_box.Application.Common.DTOs;
using y_box.Domain.Entities;

namespace y_box.Application.Admin.Commands.Products;

public class AddProductHandler : IRequestHandler<AddProductCommand, StatusResult>
{
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly IProductRepository _productRepository;
    private readonly IProcessorRepository _processorRepository;
    private readonly IPersonalComputerRepository _pcRepository;
    private readonly IVideoCardRepository _videocardRepository;
    private readonly IRAMRepository _ramRepository;
    private readonly IDiskRepository _diskRepository;
    private readonly ICaseRepository _caseRepository;
    private readonly IChargerRepository _chargerRepository;
    private readonly IMotherboardRepository _motherboardRepository;
    private readonly ICoolingRepository _coolingRepository;

    public AddProductHandler(
        IWebHostEnvironment webHostEnvironment, 
        IProductRepository productRepository,
        IProcessorRepository processorRepository,
        IPersonalComputerRepository pcRepository,
        IVideoCardRepository videoCardRepository,
        IRAMRepository ramRepository,
        IDiskRepository diskRepository,
        ICaseRepository caseRepository,
        IChargerRepository chargerRepository,
        IMotherboardRepository motherboardRepository,
        ICoolingRepository coolingRepository)
    {
        _webHostEnvironment = webHostEnvironment;
        _productRepository = productRepository;
        _processorRepository = processorRepository;
        _pcRepository = pcRepository;
        _videocardRepository = videoCardRepository;
        _ramRepository = ramRepository;
        _diskRepository = diskRepository;
        _caseRepository = caseRepository;
        _chargerRepository = chargerRepository;
        _motherboardRepository = motherboardRepository;
        _coolingRepository = coolingRepository;
    }

    public async Task<StatusResult> Handle(AddProductCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // --- 1. Image Processing Logic ---
            string imageFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
            if (!Directory.Exists(imageFolder)) Directory.CreateDirectory(imageFolder);

            // Sequence Generation: Scans existing files to determine the next index for "img{N}" naming convention
            var files = Directory.GetFiles(imageFolder, "img*.*");
            int lastNumber = 0;
            if (files.Length > 0)
            {
                lastNumber = files
                    .Select(f => Path.GetFileNameWithoutExtension(f).Replace("img", ""))
                    .Where(s => int.TryParse(s, out _))
                    .Select(int.Parse)
                    .DefaultIfEmpty(0)
                    .Max();
            }

            var savedPaths = new List<string>();
            if (request.Images != null)
            {
                foreach (var file in request.Images)
                {
                    lastNumber++;
                    string ext = Path.GetExtension(file.FileName);
                    string newName = $"img{lastNumber}{ext}";
                    string fullPath = Path.Combine(imageFolder, newName);

                    // File IO: Saves the uploaded stream to the physical web root directory
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                    savedPaths.Add($"/images/{newName}");
                }
            }

            // --- 2. Base Product Creation ---
            var product = new Product
            {
                Title = request.ProductName,
                Price = (int)request.Price,
                Quantity = request.Stock,
                Description = string.IsNullOrWhiteSpace(request.Description) ? "-" : request.Description,
                // Metadata: Photos are stored as a JSON string within the main Product table
                ImgPath = JsonSerializer.Serialize(new { PhotosProduct = savedPaths })
            };

            // Database Persistence: First save to generate the foreign key (ProductId)
            int productId = await _productRepository.AddProductAsync(product);

            // --- 3. Category-Specific Specification Mapping ---
            await AddCategorySpecifications(productId, request.Category, request.SpecificationsJson);

            return StatusResult.SuccessResult();
        }
        catch (Exception ex)
        {
            // Error Handling: Returns a failure result with the exception message
            return StatusResult.Failure($"Server Error: {ex.Message}");
        }
    }
    
    private async Task AddCategorySpecifications(int productId, string category, string specsJson)
    {
        if (string.IsNullOrEmpty(specsJson)) return;

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        // Strategy Pattern-like dispatching: Deserializes the generic JSON into a specific domain entity
        // based on the category and links it back to the primary product via ProductId.
        switch (category.ToLowerInvariant())
        {
            case "personalcomputer":
                var pc = JsonSerializer.Deserialize<PC>(specsJson, options);
                if (pc != null) { 
                    pc.IdProduct = productId; 
                    await _pcRepository.AddAsync(pc); 
                }
                break;
            case "videocard":
                var vd = JsonSerializer.Deserialize<VideoCard>(specsJson, options);
                if (vd != null) { 
                    vd.IdProduct = productId; 
                    await _videocardRepository.AddAsync(vd); 
                }
                break;
            case "case":
                var casePc = JsonSerializer.Deserialize<Case>(specsJson, options);
                if (casePc != null) { 
                    casePc.IdProduct = productId; 
                    await _caseRepository.AddAsync(casePc); 
                }
                break;
            case "processor":
                var proc = JsonSerializer.Deserialize<Processor>(specsJson, options);
                if (proc != null) { 
                    proc.IdProduct = productId; 
                    await _processorRepository.AddAsync(proc); 
                }
                break;
            case "disk":
                var disk = JsonSerializer.Deserialize<Disk>(specsJson, options);
                if (disk != null) { 
                    disk.IdProduct = productId; 
                    await _diskRepository.AddAsync(disk); 
                }
                break;
            case "ram":
                var ram = JsonSerializer.Deserialize<RAM>(specsJson, options);
                if (ram != null) { 
                    ram.IdProduct = productId; 
                    await _ramRepository.AddAsync(ram); 
                }
                break;
            case "motherboard":
                var mb = JsonSerializer.Deserialize<Motherboard>(specsJson, options);
                if (mb != null) { 
                    mb.IdProduct = productId; 
                    await _motherboardRepository.AddAsync(mb); 
                }
                break;
            case "powersupply":
                var psu = JsonSerializer.Deserialize<Charger>(specsJson, options);
                if (psu != null) { 
                    psu.IdProduct = productId; 
                    await _chargerRepository.AddAsync(psu); 
                }
                break;
            case "cooling":
                var cool = JsonSerializer.Deserialize<Cooling>(specsJson, options);
                if (cool != null) { 
                    cool.IdProduct = productId; 
                    await _coolingRepository.AddAsync(cool); 
                }
                break;
        }
    }
}