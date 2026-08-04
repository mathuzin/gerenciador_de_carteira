namespace gerenciador_de_carteira.Models;

public class AtivoModel
{
    public string? nm_ativo { get; set; }
    public int? tipo_ativo { get; set; } 
    public decimal? preco_medio { get; set; }
    public decimal? preco { get; set; }
    public decimal? total_investido { get; set; }
    public decimal? porcentagem { get; set; }
}
