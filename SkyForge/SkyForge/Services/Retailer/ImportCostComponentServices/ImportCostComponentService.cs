using Microsoft.EntityFrameworkCore;
using SkyForge.Data;
using SkyForge.Dto.RetailerDto.PurchaseBillDto;
using SkyForge.Models.AccountModel;
using SkyForge.Models.Retailer.Purchase;

namespace SkyForge.Services.Retailer.ImportCostComponentServices
{
    /// <summary>
    /// CRUD service for the import cost component master screen.
    /// Data is always scoped to the company from the JWT claim.
    /// </summary>
    public class ImportCostComponentService : IImportCostComponentService
    {
        private readonly ApplicationDbContext _context;

        public ImportCostComponentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ImportCostComponentDto>> GetAllAsync(
            Guid companyId,
            bool includeInactive = false)
        {
            var query = _context.ImportCostComponents
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && (includeInactive || c.IsActive));

            return await query
                .OrderBy(c => c.SortOrder)
                .ThenBy(c => c.Name)
                .Select(c => new ImportCostComponentDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Code = c.Code,
                    ComponentType = c.ComponentType,
                    IsVatApplicable = c.IsVatApplicable,
                    IsCapitalizable = c.IsCapitalizable,
                    IncludeInCifValue = c.IncludeInCifValue,
                    CalculationBasis = c.CalculationBasis,
                    IncludeInVatBase = c.IncludeInVatBase,
                    IsSystem = c.IsSystem,
                    IsActive = c.IsActive,
                    SortOrder = c.SortOrder,
                    DefaultAccountId = c.DefaultAccountId,
                    DefaultAccountName = c.DefaultAccount != null ? c.DefaultAccount.Name : null,
                    PayableAccountId = c.PayableAccountId,
                    PayableAccountName = c.PayableAccount != null ? c.PayableAccount.Name : null
                })
                .ToListAsync();
        }

        public async Task<ImportCostComponentDto?> GetByIdAsync(Guid companyId, Guid id)
        {
            return await _context.ImportCostComponents
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && c.Id == id)
                .Select(c => new ImportCostComponentDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Code = c.Code,
                    ComponentType = c.ComponentType,
                    IsVatApplicable = c.IsVatApplicable,
                    IsCapitalizable = c.IsCapitalizable,
                    IncludeInCifValue = c.IncludeInCifValue,
                    CalculationBasis = c.CalculationBasis,
                    IncludeInVatBase = c.IncludeInVatBase,
                    IsSystem = c.IsSystem,
                    IsActive = c.IsActive,
                    SortOrder = c.SortOrder,
                    DefaultAccountId = c.DefaultAccountId,
                    DefaultAccountName = c.DefaultAccount != null ? c.DefaultAccount.Name : null,
                    PayableAccountId = c.PayableAccountId,
                    PayableAccountName = c.PayableAccount != null ? c.PayableAccount.Name : null
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ImportCostComponentDto> CreateAsync(
            Guid companyId,
            ImportCostComponentInputDto input)
        {
            await ValidateAsync(companyId, input, null);

            var entity = new ImportCostComponent
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                Name = input.Name.Trim(),
                Code = string.IsNullOrWhiteSpace(input.Code) ? null : input.Code.Trim(),
                ComponentType = string.IsNullOrWhiteSpace(input.ComponentType)
                    ? "Expense"
                    : input.ComponentType.Trim(),
                IsVatApplicable = input.IsVatApplicable,
                IsCapitalizable = input.IsCapitalizable,
                IncludeInCifValue = input.IncludeInCifValue,
                CalculationBasis = NormalizeBasis(input.CalculationBasis),
                IncludeInVatBase = input.IncludeInVatBase,
                IsSystem = false,
                IsActive = input.IsActive,
                SortOrder = input.SortOrder,
                DefaultAccountId = input.DefaultAccountId,
                PayableAccountId = input.PayableAccountId,
                CreatedAt = DateTime.UtcNow
            };

            _context.ImportCostComponents.Add(entity);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(companyId, entity.Id)
                   ?? throw new InvalidOperationException("Could not reload the saved component.");
        }

        public async Task<ImportCostComponentDto> UpdateAsync(
            Guid companyId,
            Guid id,
            ImportCostComponentInputDto input)
        {
            var entity = await _context.ImportCostComponents
                .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == id);

            if (entity == null)
                throw new ArgumentException("Import cost component not found.");

            await ValidateAsync(companyId, input, id);

            entity.Name = input.Name.Trim();
            entity.Code = string.IsNullOrWhiteSpace(input.Code) ? null : input.Code.Trim();
            entity.ComponentType = string.IsNullOrWhiteSpace(input.ComponentType)
                ? "Expense"
                : input.ComponentType.Trim();
            entity.IsVatApplicable = input.IsVatApplicable;
            entity.IsCapitalizable = input.IsCapitalizable;
            entity.IncludeInCifValue = input.IncludeInCifValue;
            entity.CalculationBasis = NormalizeBasis(input.CalculationBasis);
            entity.IncludeInVatBase = input.IncludeInVatBase;
            entity.IsActive = input.IsActive;
            entity.SortOrder = input.SortOrder;
            entity.DefaultAccountId = input.DefaultAccountId;
            entity.PayableAccountId = input.PayableAccountId;

            // entity.IsSystem is intentionally preserved and cannot be changed by the UI.

            await _context.SaveChangesAsync();

            return await GetByIdAsync(companyId, id)
                   ?? throw new InvalidOperationException("Could not reload the updated component.");
        }

        public async Task<bool> DeleteAsync(Guid companyId, Guid id)
        {
            var entity = await _context.ImportCostComponents
                .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == id);

            if (entity == null)
                return false;

            if (entity.IsSystem)
                throw new ArgumentException("System components cannot be deleted.");

            // Soft delete keeps historical purchase bills valid.
            entity.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ImportComponentSeedResultDto> SeedDefaultsAsync(Guid companyId)
        {
            var seeds = new List<SeedComponent>
            {
                new()
                {
                    Name = "Customs Duty",
                    Code = "CD",
                    ComponentType = "Duty",
                    IsCapitalizable = true,
                    CalculationBasis = "Cif",
                    IncludeInVatBase = true,
                    SortOrder = 10,
                    AccountNames = new[] { "Customs Duty", "Import Duty", "Duty" },
                    PayableAccountNames = new[] { "Customs Duty Payable", "Import Duty Payable", "Duties & Taxes" }
                },
                new()
                {
                    Name = "Excise Duty",
                    Code = "ED",
                    ComponentType = "Duty",
                    IsCapitalizable = true,
                    CalculationBasis = "CifPlusCustoms",
                    IncludeInVatBase = true,
                    SortOrder = 20,
                    AccountNames = new[] { "Excise Duty", "Excise Duty Expense", "Duty" },
                    PayableAccountNames = new[] { "Excise Duty Payable", "Duties & Taxes" }
                },
                new()
                {
                    Name = "Import VAT",
                    Code = "IVAT",
                    ComponentType = "VAT",
                    IsVatApplicable = true,
                    IsCapitalizable = false,
                    CalculationBasis = "VatBase",
                    IncludeInVatBase = false,
                    SortOrder = 30,
                    AccountNames = new[] { "Import VAT", "VAT", "Vat" },
                    PayableAccountNames = new[] { "Import VAT Payable", "VAT Payable", "VAT" }
                },
                new()
                {
                    Name = "Freight Inward",
                    Code = "FRT",
                    ComponentType = "Expense",
                    IsCapitalizable = true,
                    CalculationBasis = "VatBase",
                    IncludeInVatBase = true,
                    SortOrder = 40,
                    AccountNames = new[] { "Freight Inward", "Freight", "Transport" },
                    PayableAccountNames = new[] { "Freight Payable", "Clearing Agent", "C&F" }
                },
                new()
                {
                    Name = "Insurance",
                    Code = "INS",
                    ComponentType = "Expense",
                    IsCapitalizable = true,
                    CalculationBasis = "VatBase",
                    IncludeInVatBase = true,
                    SortOrder = 50,
                    AccountNames = new[] { "Insurance", "Insurance Expense" },
                    PayableAccountNames = new[] { "Insurance Payable", "Clearing Agent" }
                },
                new()
                {
                    Name = "Clearing & Forwarding Agent",
                    Code = "CFA",
                    ComponentType = "Expense",
                    IsCapitalizable = true,
                    CalculationBasis = "VatBase",
                    IncludeInVatBase = true,
                    SortOrder = 60,
                    AccountNames = new[] { "Clearing Agent", "Clearing & Forwarding", "C&F" },
                    PayableAccountNames = new[] { "Clearing Agent", "C&F Payable", "Duties & Taxes" }
                },
                new()
                {
                    Name = "Bank Charges",
                    Code = "BANK",
                    ComponentType = "Expense",
                    IsCapitalizable = false,
                    IsVatApplicable = false,
                    CalculationBasis = "VatBase",
                    IncludeInVatBase = false,
                    SortOrder = 70,
                    AccountNames = new[] { "Bank Charges", "Bank Expense" },
                    PayableAccountNames = new[] { "Bank Charges Payable", "Bank" }
                },
                new()
                {
                    Name = "Local Transport",
                    Code = "LTR",
                    ComponentType = "Expense",
                    IsCapitalizable = true,
                    CalculationBasis = "VatBase",
                    IncludeInVatBase = true,
                    SortOrder = 80,
                    AccountNames = new[] { "Local Transport", "Transport", "Freight" },
                    PayableAccountNames = new[] { "Transport Payable", "Clearing Agent" }
                }
            };

            var existingNames = await _context.ImportCostComponents
                .Where(c => c.CompanyId == companyId)
                .Select(c => c.Name)
                .ToListAsync();

            var existingSet = new HashSet<string>(existingNames, StringComparer.OrdinalIgnoreCase);

            var candidateAccountNames = seeds
                .SelectMany(s => s.AccountNames.Concat(s.PayableAccountNames))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            var accounts = await _context.Accounts
                .AsNoTracking()
                .Where(a => a.CompanyId == companyId && candidateAccountNames.Contains(a.Name))
                .ToListAsync();

            var created = 0;

            foreach (var seed in seeds)
            {
                if (existingSet.Contains(seed.Name))
                    continue;

                Guid? defaultAccountId = FindAccountId(accounts, seed.AccountNames);
                Guid? payableAccountId = FindAccountId(accounts, seed.PayableAccountNames);

                _context.ImportCostComponents.Add(new ImportCostComponent
                {
                    Id = Guid.NewGuid(),
                    CompanyId = companyId,
                    Name = seed.Name,
                    Code = seed.Code,
                    ComponentType = seed.ComponentType,
                    IsVatApplicable = seed.IsVatApplicable,
                    IsCapitalizable = seed.IsCapitalizable,
                    IncludeInCifValue = seed.IncludeInCifValue,
                    CalculationBasis = NormalizeBasis(seed.CalculationBasis),
                    IncludeInVatBase = seed.IncludeInVatBase,
                    IsSystem = true,
                    IsActive = true,
                    SortOrder = seed.SortOrder,
                    DefaultAccountId = defaultAccountId,
                    PayableAccountId = payableAccountId,
                    CreatedAt = DateTime.UtcNow
                });

                existingSet.Add(seed.Name);
                created++;
            }

            if (created > 0)
                await _context.SaveChangesAsync();

            return new ImportComponentSeedResultDto
            {
                CreatedCount = created,
                Components = await GetAllAsync(companyId, true)
            };
        }

        private async Task ValidateAsync(
            Guid companyId,
            ImportCostComponentInputDto input,
            Guid? currentId)
        {
            input.Name = input.Name?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(input.Name))
                throw new ArgumentException("Component name is required.");

            if (input.Name.Length > 100)
                throw new ArgumentException("Component name cannot exceed 100 characters.");

            if (!string.IsNullOrWhiteSpace(input.Code) && input.Code.Trim().Length > 50)
                throw new ArgumentException("Component code cannot exceed 50 characters.");

            if (string.IsNullOrWhiteSpace(input.ComponentType))
                input.ComponentType = "Expense";

            if (input.ComponentType.Trim().Length > 50)
                throw new ArgumentException("Component type cannot exceed 50 characters.");

            var names = await _context.ImportCostComponents
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && (!currentId.HasValue || c.Id != currentId.Value))
                .Select(c => c.Name)
                .ToListAsync();

            if (names.Any(n => string.Equals(n, input.Name, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException("A component with this name already exists.");

            if (input.DefaultAccountId.HasValue)
            {
                var accountExists = await _context.Accounts
                    .AsNoTracking()
                    .AnyAsync(a => a.Id == input.DefaultAccountId.Value && a.CompanyId == companyId);

                if (!accountExists)
                    throw new ArgumentException("The selected default account is invalid.");
            }

            if (input.PayableAccountId.HasValue)
            {
                var payableExists = await _context.Accounts
                    .AsNoTracking()
                    .AnyAsync(a => a.Id == input.PayableAccountId.Value && a.CompanyId == companyId);

                if (!payableExists)
                    throw new ArgumentException("The selected payable account is invalid.");
            }
        }

        private static string NormalizeBasis(string? basis)
        {
            if (string.IsNullOrWhiteSpace(basis)) return "Cif";

            var value = basis.Trim();
            return value switch
            {
                "CifPlusCustoms" => value,
                "VatBase" => value,
                "Fixed" => value,
                _ => "Cif"
            };
        }

        private static Guid? FindAccountId(
            IReadOnlyCollection<Account> accounts,
            IEnumerable<string> candidateNames)
        {
            foreach (var candidate in candidateNames)
            {
                var account = accounts.FirstOrDefault(a =>
                    string.Equals(a.Name, candidate, StringComparison.OrdinalIgnoreCase));

                if (account != null) return account.Id;
            }

            return null;
        }

        private sealed class SeedComponent
        {
            public string Name { get; set; } = string.Empty;
            public string Code { get; set; } = string.Empty;
            public string ComponentType { get; set; } = "Expense";
            public bool IsVatApplicable { get; set; }
            public bool IsCapitalizable { get; set; }
            public bool IncludeInCifValue { get; set; }
            public string CalculationBasis { get; set; } = "Cif";
            public bool IncludeInVatBase { get; set; }
            public int SortOrder { get; set; }
            public string[] AccountNames { get; set; } = Array.Empty<string>();
            public string[] PayableAccountNames { get; set; } = Array.Empty<string>();
        }
    }
}
