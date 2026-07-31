using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IOTAutenticacao.Models;

/// <summary>
/// Representa a entidade Cartão no banco de dados (Oracle).
/// Guarda as credenciais de acesso físico dos usuários.
/// </summary>
[Table("TB_CARTOES")]
public class Cartao
{
    /// <summary>Identificador único gerado automaticamente pelo banco (Primary Key).</summary>
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    /// <summary>O código hexadecimal lido pelo leitor RFID (Ex: "A1 B2 C3 D4").</summary>
    [Required]
    [StringLength(50, MinimumLength = 8)]
    public string Uid { get; set; } = string.Empty;

    /// <summary>Nome do proprietário da credencial.</summary>
    [Required]
    [StringLength(100)]
    public string NomeDono { get; set; } = string.Empty;

    /// <summary>Status de acesso. Se false, a catraca/porta bloqueia a entrada mesmo o cartão existindo.</summary>
    public bool Ativo { get; set; } = true;
}
