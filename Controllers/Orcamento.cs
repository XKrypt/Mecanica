using Microsoft.AspNetCore.Mvc;

 [ApiController]
 [Route("[controller]")]
public class OrcamentoController : ControllerBase {
    


    [HttpPost]
    public IActionResult Create([FromBody] Orcamento orcamento)
    {
        
        if (orcamento.itens.Count == 0)
        {
            return StatusCode(400, "O orçamento deve conter pelo menos um item");
        }
        float valorTotal = orcamento.itens.Sum(item => item.quantidade * item.valorUnitario);
        orcamento.valorTotal = valorTotal;

        return Ok(orcamento);
    }
}