using Microsoft.EntityFrameworkCore;

namespace TFA.Identity.Database;

public class OpenIddictDbContext(DbContextOptions<OpenIddictDbContext> options) 
    : DbContext(options)
{
}