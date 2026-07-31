using IOTAutenticacao.DTOs;
using IOTAutenticacao.Services;
using Microsoft.AspNetCore.Mvc;

namespace IOTAutenticacao.Controllers;

/// <summary>
/// Controlador da API REST que gerencia as requisições HTTP para a catraca/porta IoT.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CartaoController : ControllerBase
{
    private readonly CartaoService _cartaoService;

    public CartaoController(CartaoService cartaoService)
    {
        _cartaoService = cartaoService;
    }

    /// <summary>
    /// Endpoint para cadastro administrativo de novos usuários.
    /// </summary>
    /// <param name="dto">Dados do usuário enviados no corpo da requisição (JSON).</param>
    /// <returns>HTTP 200 (OK) em caso de sucesso ou HTTP 400 (Bad Request) para erros.</returns>
    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CartaoCadastroDTO dto)
    {
        // Verificação da API Key
        var apiKeyEnviada = Request.Headers["x-api-key"].FirstOrDefault();
        var apiKeyCorreta = Environment.GetEnvironmentVariable("API_KEY");

        if (apiKeyEnviada != apiKeyCorreta)
        {
            Console.WriteLine("[ALERTA] Tentativa de cadastro com API Key inválida.");
            return Unauthorized(new { erro = "Acesso negado. API Key inválida." });
        }

        var resultado = await _cartaoService.CadastrarCartaoAsync(dto);

        if (resultado.StartsWith("Erro"))
            return BadRequest(new { erro = resultado });

        return Ok(new { mensagem = $"Cartão de {dto.NomeDono} cadastrado com sucesso!" });
    }

    /// <summary>
    /// Endpoint de consumo pelo Microcontrolador (ESP32) para validação em tempo real.
    /// </summary>
    /// <param name="request">O UID lido pelo sensor RFID no formato JSON.</param>
    /// <returns>HTTP 200 (OK) se a catraca/porta deve abrir, ou HTTP 401 (Unauthorized) se deve bloquear.</returns>
    [HttpPost("autenticar")]
    public async Task<IActionResult> Autenticar([FromBody] CartaoRequest request)
    {
        // Verificação da API Key
        var apiKeyEnviada = Request.Headers["x-api-key"].FirstOrDefault();
        var apiKeyCorreta = Environment.GetEnvironmentVariable("API_KEY");

        if (apiKeyEnviada != apiKeyCorreta)
        {
            Console.WriteLine($"Usuário Falso. UID lido: {request.Uid}");
            return Unauthorized(new { erro = "Dispositivo não autorizado." });
        }

        Console.WriteLine($"\nLendo aproximação. UID: {request.Uid}");

        var cartaoValido = await _cartaoService.ValidarAcessoAsync(request.Uid);

        if (cartaoValido != null)
        {
            Console.WriteLine($"Acesso Liberado para: {cartaoValido.NomeDono}");
            return Ok(new { mensagem = "Acesso Liberado", usuario = cartaoValido.NomeDono });
        }

        Console.WriteLine("Cartão não encontrado ou bloqueado.");
        return Unauthorized();
    }
}
