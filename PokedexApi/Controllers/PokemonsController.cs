using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PokedexApi.Data;
using PokedexApi.Models;

namespace PokedexApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PokemonsController : ControllerBase
{
	private readonly AppDbContext _db;

	public PokemonsController(AppDbContext db)
	{
		_db = db;
	}

	// GET: api/pokemons?search=charizard
	[HttpGet]
	public async Task<IActionResult> GetAll([FromQuery] string? search)
	{
		var q = _db.Pokemons.AsQueryable();

		if (!string.IsNullOrWhiteSpace(search))
		{
			var s = search.Trim().ToLower();
			q = q.Where(p => p.Name.ToLower().Contains(s));
		}

		var pokemons = await q.OrderBy(p => p.DexNumber).ToListAsync();
		return Ok(pokemons);
	}


	// GET: api/pokemons/1
	[HttpGet("{id}")]
	public async Task<IActionResult> GetById(int id)
	{
		var pokemon = await _db.Pokemons.FindAsync(id);
		if (pokemon == null) return NotFound();

		return Ok(pokemon);
	}

	// POST: api/pokemons
	[HttpPost]
	public async Task<IActionResult> Create(Pokemon pokemon)
	{
		pokemon.Name = pokemon.Name.ToLower().Trim();

		_db.Pokemons.Add(pokemon);
		await _db.SaveChangesAsync();

		return Ok(pokemon);
	}

	// PUT: api/pokemons/1
	[HttpPut("{id}")]
	public async Task<IActionResult> Update(int id, Pokemon updated)
	{
		var pokemon = await _db.Pokemons.FindAsync(id);
		if (pokemon == null) return NotFound();

		pokemon.DexNumber = updated.DexNumber;
		pokemon.Name = updated.Name.ToLower().Trim();
		pokemon.ImageUrl = updated.ImageUrl;
		pokemon.Type1 = updated.Type1;
		pokemon.Type2 = updated.Type2;
		pokemon.Hp = updated.Hp;
		pokemon.Attack = updated.Attack;
		pokemon.Defense = updated.Defense;

		await _db.SaveChangesAsync();
		return Ok(pokemon);
	}

	// DELETE: api/pokemons/1
	[HttpDelete("{id}")]
	public async Task<IActionResult> Delete(int id)
	{
		var pokemon = await _db.Pokemons.FindAsync(id);
		if (pokemon == null) return NotFound();

		_db.Pokemons.Remove(pokemon);
		await _db.SaveChangesAsync();

		return NoContent();
	}
}
