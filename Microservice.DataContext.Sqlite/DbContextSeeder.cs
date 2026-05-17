using Microsoft.EntityFrameworkCore;

// A generic base class to simplify seeding operations
public abstract class DbContextSeeder<TContext> where TContext : DbContext
{
    public abstract void Seed(TContext context);
}
