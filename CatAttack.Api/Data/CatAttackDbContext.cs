using Microsoft.EntityFrameworkCore;

namespace CatAttack.Api.Data;

public class CatAttackDbContext(DbContextOptions<CatAttackDbContext> options) : DbContext(options)
{
    // Add DbSet<T> properties here as game entities (Models/) are introduced.
}
