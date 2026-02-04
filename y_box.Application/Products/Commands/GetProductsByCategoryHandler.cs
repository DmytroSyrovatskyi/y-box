using MediatR;
using y_box.Application.Common.DTOs;
using y_box.Application.Products.DTOs;
using y_box.Application.Products.Queries;
using y_box.Application.Interfaces;
using y_box.Domain.Entities;

namespace y_box.Application.Products.Commands;

public class GetProductsByCategoryHandler : IRequestHandler<GetProductsByCategoryQuery, ProductListResult>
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

    private readonly Dictionary<string, Func<Task<List<BaseProductDto>>>> _categoryHandlers;

    public GetProductsByCategoryHandler(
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

        _categoryHandlers = new Dictionary<string, Func<Task<List<BaseProductDto>>>>
        {
            { "processor", () => GetJoinedProductsAsync<Processor>(_processorRepository.GetAllAsync) },
            { "personalcomputer", () => GetJoinedProductsAsync<PC>(_pcRepository.GetAllAsync) },
            { "videocard", () => GetJoinedProductsAsync<VideoCard>(_videocardRepository.GetAllAsync) },
            { "ram", () => GetJoinedProductsAsync<RAM>(_ramRepository.GetAllAsync) },
            { "disk", () => GetJoinedProductsAsync<Disk>(_diskRepository.GetAllAsync) },
            { "case", () => GetJoinedProductsAsync<Case>(_caseRepository.GetAllAsync) },
            { "powersupply", () => GetJoinedProductsAsync<Charger>(_chargerRepository.GetAllAsync) },
            { "motherboard", () => GetJoinedProductsAsync<Motherboard>(_motherboardRepository.GetAllAsync) },
            { "cooling", () => GetJoinedProductsAsync<Cooling>(_coolingRepository.GetAllAsync) }
        };
    }

    public async Task<ProductListResult> Handle(GetProductsByCategoryQuery request, CancellationToken cancellationToken)
    {
        var category = request.Category?.ToLowerInvariant() ?? string.Empty;

        if (_categoryHandlers.TryGetValue(category, out var handler))
        {
            var products = await handler();
            return ProductListResult.SuccessResult(products);
        }

        return ProductListResult.Failure($"Category '{request.Category}' not found");
    }

    private async Task<List<BaseProductDto>> GetJoinedProductsAsync<T>(Func<Task<List<T>>> getSpecificAll) 
        where T : class, IProductComponent
    {
        var products = await _productRepository.GetAllAsync();
        var specificItems = await getSpecificAll();
        
        var result = from p in products
                     join s in specificItems on p.Id equals s.IdProduct
                     select MapToBaseDto(p);

        return result.ToList();
    }

    private static BaseProductDto MapToBaseDto(Product p)
    {
        return new BaseProductDto
        {
            ProductId = p.Id,
            ProductName = p.Title,
            Price = p.Price,
            ImgPath = p.ImgPath,
            Quantity = p.Quantity
        };
    }
}