using Microsoft.EntityFrameworkCore;
using y_box.Domain.Entities;
using y_box.Application.Interfaces;
using y_box.Infrastructure.Persistence;
using System.Linq.Expressions;

namespace y_box.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // --- Basic CRUD ---
    public async Task<int> AddProductAsync(Product product) { await _context.Product.AddAsync(product); await _context.SaveChangesAsync(); return product.Id; }
    public Task<List<Product>> GetAllAsync() => _context.Product.ToListAsync();
    public Task<Product?> GetAsync(int id) => _context.Product.FindAsync(id).AsTask();
    public Task<List<Product>> GetProductsByIdsAsync(List<int> ids) => _context.Product.Where(p => ids.Contains(p.Id)).ToListAsync();
    public async Task<Product> DeleteProductAsync(Product product) { _context.Product.Remove(product); await _context.SaveChangesAsync(); return product; }
    
    public async Task<Product> UpdateProductAsync(Product product)
    {
        var local = _context.Product.Local.FirstOrDefault(entry => entry.Id == product.Id);
        if (local != null) _context.Entry(local).State = EntityState.Detached;
        _context.Entry(product).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return product;
    }

    // --- Main Filtering Logic ---
    public async Task<List<Product>> GetSortedProductsAsync(string category, Dictionary<string, List<string>> filters)
    {
        // 1. Clean up the filters: remove nulls or empty selections
        var activeFilters = filters?
            .Where(f => f.Value != null && f.Value.Any(v => !string.IsNullOrWhiteSpace(v)))
            .ToDictionary(f => f.Key, f => f.Value) ?? new Dictionary<string, List<string>>();

        // 2. We ALWAYS fetch IDs from the technical table because Product table doesn't have a category column.
        // If activeFilters is empty, GetGenericIds will simply return all IDs for that category.
        List<int> productIds = category.ToLower() switch
        {
            "personalcomputer" => await GetGenericIds(_context.PC.AsQueryable(), activeFilters, GetPcMap()),
            "processor"        => await GetGenericIds(_context.Processor.AsQueryable(), activeFilters, GetProcessorMap()),
            "videocard"        => await GetGenericIds(_context.VideoCard.AsQueryable(), activeFilters, GetVideoCardMap()),
            "ram"              => await GetGenericIds(_context.RAM.AsQueryable(), activeFilters, GetRamMap()),
            "case"             => await GetGenericIds(_context.Case.AsQueryable(), activeFilters, GetCaseMap()),
            "disk"             => await GetGenericIds(_context.Disk.AsQueryable(), activeFilters, GetDiskMap()),
            "powersupply"      => await GetGenericIds(_context.Charger.AsQueryable(), activeFilters, GetChargerMap()),
            "cooling"          => await GetGenericIds(_context.Cooling.AsQueryable(), activeFilters, GetCoolingMap()),
            "motherboard"      => await GetGenericIds(_context.Motherboard.AsQueryable(), activeFilters, GetMotherboardMap()),
            _                  => new List<int>()
        };

        if (!productIds.Any())
            return new List<Product>();

        // 3. Finally, fetch the actual Product entities using the discovered IDs
        return await _context.Product
            .Where(p => productIds.Contains(p.Id))
            .ToListAsync();
    }

    private async Task<List<int>> GetGenericIds<T>(IQueryable<T> dbSet, Dictionary<string, List<string>> filters, Dictionary<string, Expression<Func<T, string>>> mapping) where T : class
    {
        // If no filters are provided, return all IDs in this technical table
        if (filters == null || !filters.Any())
        {
            return await dbSet.Select(item => EF.Property<int>(item, "IdProduct")).ToListAsync();
        }

        IQueryable<T> query = dbSet;
        
        foreach (var (key, values) in filters)
        {
            if (mapping.TryGetValue(key.ToLower(), out var selector))
            {
                var cleanValues = values.Select(v => v.Replace(" Series", "").Trim()).ToList();
                IQueryable<T> filterStep = null;

                foreach (var val in cleanValues)
                {
                    var pattern = "%" + val + "%";
                    var match = dbSet.Where(item => EF.Functions.Like(EF.Property<string>(item, GetMemberName(selector)), pattern));
                    filterStep = (filterStep == null) ? match : filterStep.Union(match);
                }

                if (filterStep != null)
                {
                    var stepIds = await filterStep.Select(item => EF.Property<int>(item, "IdProduct")).ToListAsync();
                    // Intersect logic (AND) between different attribute groups
                    query = query.Where(item => stepIds.Contains(EF.Property<int>(item, "IdProduct")));
                }
            }
        }

        return await query.Select(item => EF.Property<int>(item, "IdProduct")).Distinct().ToListAsync();
    }

    private string GetMemberName<T>(Expression<Func<T, string>> expression)
    {
        if (expression.Body is MemberExpression m) return m.Member.Name;
        if (expression.Body is UnaryExpression u && u.Operand is MemberExpression m2) return m2.Member.Name;
        throw new ArgumentException("Invalid expression");
    }

    #region Full Technical Mappings

    private Dictionary<string, Expression<Func<Motherboard, string>>> GetMotherboardMap() => new() {
        { "socket", m => m.Socket },
        { "chipset", m => m.Chipset },
        { "form_factor", m => m.Form_Factor },
        { "memory_type", m => m.Type },
        { "memory_slots", m => m.Memory_Slots },
        { "m2_slots", m => m.M2_Slots },
        { "pcie_x16", m => m.PCIe_x16 },
        { "backlight", m => m.Backlight },
        { "wireless", m => m.Wireless }
    };

    private Dictionary<string, Expression<Func<Case, string>>> GetCaseMap() => new() {
        { "case_type", c => c.CaseType },
        { "color", c => c.Color },
        { "side_panel", c => c.SidePanel },
        { "motherboard_standards", c => c.MotherboardStandards },
        { "material", c => c.Material }
    };

    private Dictionary<string, Expression<Func<Processor, string>>> GetProcessorMap() => new() {
        { "socket_processor_sort", p => p.socket },
        { "type_processor_sort", p => p.model_processora },
        { "company", p => p.company }
    };

    private Dictionary<string, Expression<Func<VideoCard, string>>> GetVideoCardMap() => new() {
        { "series", v => v.series },
        { "model", v => v.model },
        { "memory_config", v => v.memory_config },
    };

    private Dictionary<string, Expression<Func<RAM, string>>> GetRamMap() => new() {
        { "memory_type", r => r.memory_type },
        { "total_capacity", r => r.total_capacity },
        { "clock_speed", r => r.clock_speed },
        { "modules_count", r => r.modules_count },
        { "cas_latency", r => r.cas_latency },
    };

    private Dictionary<string, Expression<Func<Disk, string>>> GetDiskMap() => new() {
        { "type", d => d.type },
        { "capacity", d => d.capacity_gb },
        { "form_factor", d => d.form_factor },
        { "disk_interface", d => d.disk_interface },
        { "rotation_speed", d => d.rotation_speed },
    };

    private Dictionary<string, Expression<Func<Charger, string>>> GetChargerMap() => new() {
        { "power", c => c.Power },
        { "efficiency", c => c.Efficiency },
        { "protection", c => c.Protection },
        { "cabling", c => c.Cabling },
        { "psu_standard", c => c.Standard },
        { "pfc", c => c.PFC },
    };

    private Dictionary<string, Expression<Func<Cooling, string>>> GetCoolingMap() => new() {
        { "cooling_type", c => c.Cooling_Type },
        { "socket_amd", c => c.Socket_AMD },
        { "socket_intel", c => c.Socket_Intel },
        { "fan_size", c => c.Fan_Size },
        { "backlight", c => c.Backlight },
        { "tdp_rating", c => c.TDP_Rating },
        { "radiator_size_mm", c => c.Radiator_Size_mm },
    };

    private Dictionary<string, Expression<Func<PC, string>>> GetPcMap() => new() {
        { "processor", p => p.processor },
        { "ram", p => p.memory_config },
        { "videocard", p => p.video_card }
    };

    #endregion
}