namespace ConnectPlus.WebAPI.DTO;

public class ContatoDTO
{
    public string FormaContato { get; set; } = null!;
    public string Nome { get; set; } = null!; 
    public IFormFile? Imagem { get; set; }
    public Guid? IdTipoContato { get; set; } 
    public string? TipoContato { get; set; }
}
