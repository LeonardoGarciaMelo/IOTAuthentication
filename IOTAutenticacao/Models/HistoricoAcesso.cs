using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IOTAutenticacao.Models;

/// <summary>
/// Tabela de auditoria para registrar todas as tentativas de acesso na catraca/porta.
/// </summary>
[Table("TB_HISTORICO_ACESSOS")]
public class HistoricoAcesso
{
    /// <summary>Identificador único do registro de log.</summary>
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    /// <summary>O UID do cartão que tentou o acesso.</summary>
    [Required]
    [StringLength(50)]
    public string UidCartao { get; set; } = string.Empty;

    /// <summary>Nome do usuário (pode ser nulo se um cartão desconhecido for passado).</summary>
    [StringLength(100)]
    public string? NomeUsuario { get; set; }

    /// <summary>Data e hora exata da tentativa de acesso.</summary>
    public DateTime DataAcesso { get; set; } = DateTime.Now;

    /// <summary>Resultado da operação (ex: SUCESSO, NEGADO_INATIVO, NAO_ENCONTRADO).</summary>
    [Required]
    [StringLength(20)]
    public string StatusOperacao { get; set; } = string.Empty;

    /// <summary>Identificador de qual catraca/porta gerou o log.</summary>
    [StringLength(50)]
    public string DispositivoId { get; set; } = "ESP32_Principal";
}
