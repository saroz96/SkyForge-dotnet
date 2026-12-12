using Microsoft.EntityFrameworkCore;
using SkyForge.Data;
using SkyForge.Services.Hms;
using System.Data;

namespace SkyForge.Services.Hms
{
    public class UhidGenerator : IUhidGenerator
    {
        private readonly ApplicationDbContext _db;

        public UhidGenerator(ApplicationDbContext db) => _db = db;

        public async Task<string> GenerateNextAsync(Guid companyId, CancellationToken ct = default)
        {
            const string sql = @"
                INSERT INTO uhid_sequences (""CompanyId"", ""LastNumber"", ""UpdatedAt"")
                VALUES (@companyId, 1, NOW())
                ON CONFLICT (""CompanyId"")
                DO UPDATE SET
                    ""LastNumber"" = uhid_sequences.""LastNumber"" + 1,
                    ""UpdatedAt""  = NOW()
                RETURNING ""LastNumber"";";

            // ⚠️ IMPORTANT: do NOT wrap this in `await using` / `using`.
            // The DbContext owns the connection and disposes it when the request scope ends.
            // Disposing it here would break the subsequent SaveChangesAsync on the same DbContext.
            var conn = _db.Database.GetDbConnection();

            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(ct);

            await using var cmd = conn.CreateCommand();   // ✅ the NpgsqlCommand IS ours to dispose
            cmd.CommandText = sql;

            var p = cmd.CreateParameter();
            p.ParameterName = "@companyId";
            p.Value = companyId;
            cmd.Parameters.Add(p);

            var result = await cmd.ExecuteScalarAsync(ct);

            var nextNumber = result switch
            {
                long l => l,
                int  i => i,
                _ => throw new InvalidOperationException(
                        $"Unexpected UHID sequence return type: {result?.GetType().Name}")
            };

            return $"HMS-{DateTime.UtcNow.Year}-{nextNumber:D6}";
        }
    }
}