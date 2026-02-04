using MediatR;
using y_box.Application.Interfaces;
using y_box.Application.Common.DTOs;
using Microsoft.AspNetCore.Hosting;
using System.Text.Json;
using System.IO;

namespace y_box.Application.Admin.Commands.Products;

public class DeleteProductHandler : IRequestHandler<DeleteProductCommand, StatusResult>
{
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
    private readonly IWebHostEnvironment _webHostEnvironment;

    public DeleteProductHandler(
        IProductRepository productRepository,
        IProcessorRepository processorRepository,
        IPersonalComputerRepository pcRepository,
        IVideoCardRepository videoCardRepository,
        IRAMRepository ramRepository,
        IDiskRepository diskRepository,
        ICaseRepository caseRepository,
        IChargerRepository chargerRepository,
        IMotherboardRepository motherboardRepository,
        ICoolingRepository coolingRepository,
        IWebHostEnvironment webHostEnvironment)
    {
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
        _webHostEnvironment = webHostEnvironment;
    }

    public async Task<StatusResult> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        try 
        {
            // Initial check: Verify the product exists in the database before proceeding with deletion
            var product = await _productRepository.GetAsync(request.Id);
            if (product == null)
            {
                return StatusResult.Failure("Товар не знайдено.");
            }

            // --- 1. Physical Assets Cleanup ---
            if (!string.IsNullOrEmpty(product.ImgPath))
            {
                try 
                {
                    // Resilience: Handle cases where multiple image paths are stored as a JSON array
                    var photos = JsonSerializer.Deserialize<List<string>>(product.ImgPath);
                    if (photos != null)
                    {
                        foreach (var photoPath in photos)
                        {
                            var fullPath = Path.Combine(_webHostEnvironment.WebRootPath, photoPath.TrimStart('/'));
                            // Garbage collection: Remove the file from storage to prevent orphaned files (leaking disk space)
                            if (File.Exists(fullPath))
                            {
                                File.Delete(fullPath);
                            }
                        }
                    }
                }
                catch (JsonException)
                {
                    // Fallback: If ImgPath is a plain string instead of JSON, attempt to delete the single file
                    var fullPath = Path.Combine(_webHostEnvironment.WebRootPath, product.ImgPath.TrimStart('/'));
                    if (File.Exists(fullPath)) File.Delete(fullPath);
                }
            }

            // --- 2. Category-Specific Data Removal ---
            var category = request.Category.ToLowerInvariant();
            // Manual Cascade: Delete related records in sub-tables (e.g., Processors, RAM) to maintain referential integrity
            switch (category)
            {
                case "processor":        await _processorRepository.DeleteByProductIdAsync(request.Id); break;
                case "personalcomputer": await _pcRepository.DeleteByProductIdAsync(request.Id); break;
                case "videocard":        await _videocardRepository.DeleteByProductIdAsync(request.Id); break;
                case "ram":              await _ramRepository.DeleteByProductIdAsync(request.Id); break;
                case "disk":             await _diskRepository.DeleteByProductIdAsync(request.Id); break;
                case "case":             await _caseRepository.DeleteByProductIdAsync(request.Id); break;
                case "powersupply":      await _chargerRepository.DeleteByProductIdAsync(request.Id); break;
                case "motherboard":      await _motherboardRepository.DeleteByProductIdAsync(request.Id); break;
                case "cooling":          await _coolingRepository.DeleteByProductIdAsync(request.Id); break;
                default:
                    return StatusResult.Failure($"Категорія '{request.Category}' не підтримується.");
            }

            // --- 3. Final Product Deletion ---
            // After cleaning up files and specific traits, remove the primary record from the Product table
            await _productRepository.DeleteProductAsync(product);
            
            return StatusResult.SuccessResult();
        }
        catch (Exception ex)
        {
            // Global Exception Handling: Capture disk IO or DB transaction errors
            return StatusResult.Failure($"Помилка: {ex.Message}");
        }
    }
}