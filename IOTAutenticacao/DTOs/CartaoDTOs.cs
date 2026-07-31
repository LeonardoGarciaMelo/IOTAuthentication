using System.ComponentModel.DataAnnotations;

namespace IOTAutenticacao.DTOs;

/// <summary>
/// Objeto de Transferência de Dados (DTO) usado para o cadastro de novos usuários.
/// Oculta o campo 'Id' para evitar ataques de Mass Assignment, deixando a geração a cargo do banco.
/// </summary>
public class CartaoCadastroDTO
{
    /// <summary>O código hexadecimal lido pelo leitor RFID.</summary>
    [Required(ErrorMessage = "O UID é obrigatório.")]
    public string Uid { get; set; } = string.Empty;

    /// <summary>Nome do proprietário da credencial.</summary>
    [Required(ErrorMessage = "O nome do dono é obrigatório.")]
    public string NomeDono { get; set; } = string.Empty;
}

/// <summary>
/// Objeto de Transferência de Dados (DTO) usado para receber requisições de leitura do microcontrolador (ESP32).
/// </summary>
public class CartaoRequest
{
    /// <summary>O código hexadecimal lido pelo leitor RFID no momento do acesso.</summary>
    [Required]
    public string Uid { get; set; } = string.Empty;
}
