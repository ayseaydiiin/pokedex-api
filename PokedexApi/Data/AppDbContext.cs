using Microsoft.EntityFrameworkCore;
using PokedexApi.Models;

namespace PokedexApi.Data;

public class AppDbContext : DbContext
{
	public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

	public DbSet<Pokemon> Pokemons => Set<Pokemon>();
}