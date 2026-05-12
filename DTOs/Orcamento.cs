

using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class Orcamento
{
    [Required(ErrorMessage = "O Id do Cliente é necessário")]
    public int clienteId { get; set; }
    [Required(ErrorMessage = "O Id do Veículo é necessário")]
    public int veiculoId { get; set; }
    
    [Required]
    public required List<Item> itens { get; set; } = new List<Item>();

    public float? valorTotal { get; set; }
}
