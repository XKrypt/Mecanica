
using System.ComponentModel.DataAnnotations;

public class Item
{
    [Required(ErrorMessage = "A descrição é necessária")]
    public string descricao {get; set;}


    [Required]
    [Range(0.01f, float.MaxValue, ErrorMessage = "A quantidade deve ser maior que zero")]
    public int quantidade {get; set;}

    [Required]
    [Range(0.01f, float.MaxValue, ErrorMessage = "O valor deve ser maior que 0(zero)")]
    public float valorUnitario {get; set;}
}