namespace PokedexApi.Models;

public class Pokemon
{
	public int Id { get; set; }
	public int DexNumber { get; set; }
	public string Name { get; set; } = "";
	public string? ImageUrl { get; set; }
	public string? Type1 { get; set; }
	public string? Type2 { get; set; }
	public int Hp { get; set; }
	public int Attack { get; set; }
	public int Defense { get; set; }
}