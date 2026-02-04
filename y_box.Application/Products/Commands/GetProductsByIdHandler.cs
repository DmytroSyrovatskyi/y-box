using MediatR;
using y_box.Application.Common.DTOs;
using y_box.Application.Products.DTOs;
using y_box.Application.Products.Queries;
using y_box.Application.Interfaces;
using y_box.Domain.Entities;

namespace y_box.Application.Products.Commands;

public class GetProductsByIdHandler : IRequestHandler<GetProductByIdQuery, ProductDetailsResult>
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

    public GetProductsByIdHandler(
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
    }

    public async Task<ProductDetailsResult> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        if (!int.TryParse(request.Id, out int productId))
        {
            return ProductDetailsResult.Failure("Invalid product ID format.");
        }

        try 
        {
            var product = await _productRepository.GetAsync(productId);
            if (product == null)
            {
                return ProductDetailsResult.Failure("Product not found.");
            }

            var baseDto = new BaseProductDto
            {
                ProductId = product.Id,
                ProductName = product.Title,
                CategoryName = request.Category,
                Price = product.Price,
                ImgPath = product.ImgPath,
                Quantity = product.Quantity,
                Description = product.Description
            };

            ProductDetailsDto? details = request.Category.ToLowerInvariant() switch
            {
                "processor"        => await GetProcessorDetails(productId, baseDto),
                "personalcomputer" => await GetPCDetails(productId, baseDto),
                "videocard"        => await GetVideoCardDetails(productId, baseDto),
                "ram"              => await GetRAMDetails(productId, baseDto),
                "disk"             => await GetDiskDetails(productId, baseDto),
                "case"             => await GetCaseDetails(productId, baseDto),
                "powersupply"      => await GetChargerDetails(productId, baseDto),
                "motherboard"      => await GetMotherboardDetails(productId, baseDto),
                "cooling"          => await GetCoolingDetails(productId, baseDto),
                _                  => null
            };

            if (details == null)
            {
                return ProductDetailsResult.Failure($"Details for category '{request.Category}' not found or unsupported.");
            }

            return ProductDetailsResult.SuccessResult(details);
        }
        catch (Exception ex)
        {
            return ProductDetailsResult.Failure($"An error occurred: {ex.Message}");
        }
    }
    private async Task<ProductDetailsDto?> GetCoolingDetails(int productId, BaseProductDto baseDto)
    {
        var item = await _coolingRepository.GetAsync(productId);
        if (item == null) return null;

        var dto = new CoolingDto
        {
            cooling_type = item.Cooling_Type,
            socket_amd = item.Socket_AMD,
            socket_intel = item.Socket_Intel,
            tdp_rating = item.TDP_Rating,
            mtbf = item.MTBF,
            radiator_material = item.Radiator_Material,
            radiator_size_mm = item.Radiator_Size_mm,
            heatpipes_count = item.Heatpipes_Count,
            pump_connector = item.Pump_Connector,
            fan_count = item.Fan_Count,
            fan_size = item.Fan_Size,
            rotation_speed = item.Rotation_Speed,
            noise_level_max = item.Noise_Level_Max,
            backlight = item.Backlight,
            dimensions_mm = item.Dimensions_mm,
            weight_g = item.Weight_g,
            warranty = item.Warranty
        };

        return new ProductDetailsDto { Product = baseDto, Object = dto };
    }

    private async Task<ProductDetailsDto?> GetMotherboardDetails(int productId, BaseProductDto baseDto)
    {
        var item = await _motherboardRepository.GetAsync(productId);
        if (item == null) return null;

        var dto = new MotherboardDto
        {
            model = item.Model,
            form_factor = item.Form_Factor,
            socket = item.Socket,
            chipset = item.Chipset,
            cpu_support = item.CPU_Support,
            gaming_oriented = item.Gaming_Oriented,
            backlight = item.Backlight,
            type = item.Type,
            memory_slots = item.Memory_Slots,
            max_capacity = item.Max_Capacity,
            standard_frequencies = item.Standard_Frequencies,
            os_frequencies = item.OC_Frequencies,
            m2_slots = item.M2_Slots,
            sata3 = item.SATA3,
            pcie_x16 = item.PCIe_x16,
            pcie_x1 = item.PCIe_x1,
            raid_support = item.RAID_Support,
            multi_gpu = item.Multi_GPU,
            audio = item.Audio,
            lan = item.LAN,
            wireless = item.Wireless,
            external = item.External,
            internal_value = item.Internal
        };

        return new ProductDetailsDto { Product = baseDto, Object = dto };
    }

    private async Task<ProductDetailsDto?> GetChargerDetails(int productId, BaseProductDto baseDto)
    {
        var item = await _chargerRepository.GetAsync(productId);
        if (item == null) return null;

        var dto = new ChargerDto
        {
            standard = item.Standard,
            power = item.Power,
            efficiency = item.Efficiency,
            pfc = item.PFC,
            cabling = item.Cabling,
            protection = item.Protection,
            main = item.Main,
            cpu = item.CPU,
            pci_e = item.PCI_E,
            sata = item.SATA,
            molex_fdd = item.Molex_FDD
        };

        return new ProductDetailsDto { Product = baseDto, Object = dto };
    }

    private async Task<ProductDetailsDto?> GetCaseDetails(int productId, BaseProductDto baseDto)
    {
        var item = await _caseRepository.GetAsync(productId);
        if (item == null) return null;

        var dto = new CaseDto
        {
            case_type = item.CaseType,
            side_panel = item.SidePanel,
            illumination = item.Illumination,
            motherboard_standards = item.MotherboardStandards,
            psu_standard = item.PsuStandard,
            internal_drive_bays = item.InternalDriveBays,
            expansion_slots = item.ExpansionSlots,
            max_gpu_length_mm = item.MaxGpuLength,
            max_cpu_cooler_height_mm = item.MaxCpuCoolerHeight,
            max_fans_count = item.MaxFans,
            installed_fans_count = item.InstalledFans,
            installed_fans_details = item.InstalledFansDetails,
            controls = item.Controls,
            connectors = item.Connectors,
            material = item.Material,
            color = item.Color,
            dimensions_mm = item.Dimensions,
            weight_kg = item.Weight
        };

        return new ProductDetailsDto { Product = baseDto, Object = dto };
    }

    private async Task<ProductDetailsDto?> GetDiskDetails(int productId, BaseProductDto baseDto)
    {
        var disk = await _diskRepository.GetAsync(productId);
        if (disk == null) return null;

        var dto = new DiskDto
        {
            type = disk.type,
            capacity = disk.capacity_gb,
            form_factor = disk.form_factor,
            disk_interface = disk.disk_interface,
            cache_mb = disk.cache_mb,
            rotation_speed = disk.rotation_speed,
            max_read_speed = disk.read_speed_max,
            max_write_speed = disk.write_speed_max,
            iops_read_write = $"{disk.random_read_iops} / {disk.random_write_iops}",
            reliability_mtbf = disk.mtbf,
            tbw_limit = disk.tbw,
            radiator = disk.has_radiator,
            technologies = disk.additional_info,
            color = disk.color,
            dimensions = disk.dimensions
        };

        return new ProductDetailsDto { Product = baseDto, Object = dto };
    }

    private async Task<ProductDetailsDto?> GetRAMDetails(int productId, BaseProductDto baseDto)
    {
        var ram = await _ramRepository.GetAsync(productId);
        if (ram == null) return null;

        var dto = new RAMDto
        {
            series = ram.series,
            memory_type = ram.memory_type,
            total_capacity = ram.total_capacity,
            module_capacity = ram.module_capacity,
            modules_count = ram.modules_count,
            clock_speed = ram.clock_speed,
            transfer_rate = ram.transfer_rate,
            cas_latency = ram.cas_latency,
            oc_profiles = ram.oc_profiles,
            cooling = ram.cooling,
            ecc_support = ram.ecc_support,
            rgb = ram.rgb,
            color = ram.color
        };

        return new ProductDetailsDto { Product = baseDto, Object = dto };
    }

    private async Task<ProductDetailsDto?> GetProcessorDetails(int productId, BaseProductDto baseDto)
    {
        var processor = await _processorRepository.GetAsync(productId);
        if (processor == null) return null;

        var dto = new ProcessorDto
        {
            model_processora = processor.model_processora,
            series = processor.series,
            socket = processor.socket,
            cores = processor.cores,
            threads = processor.threads,
            frequency = processor.frequency,
            max_turbo_frequency = processor.max_turbo_frequency,
            memory_types = processor.memory_types,
            max_memory_Size = processor.max_memory_size,
            power = processor.power
        };

        return new ProductDetailsDto { Product = baseDto, Object = dto };
    }

    private async Task<ProductDetailsDto?> GetPCDetails(int productId, BaseProductDto baseDto)
    {
        var pc = await _pcRepository.GetAsync(productId);
        if (pc == null) return null;

        var dto = new PersonalComputerDto
        {
            processor = pc.processor,
            processor_series = pc.processor_series,
            cpu_cores = pc.cpu_cores,
            cpu_threads = pc.cpu_threads,
            frequency = pc.frequency,
            video_card = pc.video_card,
            multi_monitor = pc.multi_monitor,
            memory_config = pc.memory_config,
            ram = pc.ram,
            ram_frequencies = pc.ram_frequencies,
            ram_capacity = pc.ram_capacity,
            power_supply = pc.power_supply,
            ssd = pc.ssd,
            hdd = pc.hdd,
            korpus = pc.korpus
        };

        return new ProductDetailsDto { Product = baseDto, Object = dto };
    }

    private async Task<ProductDetailsDto?> GetVideoCardDetails(int productId, BaseProductDto baseDto)
    {
        var videocard = await _videocardRepository.GetAsync(productId);
        if (videocard == null) return null;

        var dto = new VideoCardDto
        {
            model = videocard.model,
            series = videocard.series,
            base_clock = videocard.base_clock,
            boost_clock = videocard.boost_clock,
            memory_config = videocard.memory_config,
            memory_interface = videocard.memory_interface,
            memory_type = videocard.memory_type,
            multi_monitor = videocard.multi_monitor,
            max_temperature = videocard.max_temperature
        };

        return new ProductDetailsDto { Product = baseDto, Object = dto };
    }
}