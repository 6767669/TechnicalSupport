using Microsoft.EntityFrameworkCore;
using TechnicalSupport.Models;

namespace TechnicalSupport.Data;

public class TechnicalSupportDbContext(DbContextOptions<TechnicalSupportDbContext> options)
    : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
}
