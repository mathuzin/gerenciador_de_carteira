namespace gerenciador_de_carteira.Models;

public class UserModel 
{
    public string? id_usuario { get; set; }
    public string? email { get; set; }
    public string? senha { get; set; }
    public string? telefone { get; set; }
    public List<Carteira>? carteira { get; set; }
}
