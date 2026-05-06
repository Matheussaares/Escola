using Escola.Domain.Entities;
using Escola.Domain.Intefaces; // Conforme estava no namespace do seu projeto
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Escola.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // 🔒 Esta linha atende à exigência do professor: exige token para todos os métodos!
    public class AlunoController : ControllerBase
    {
        private readonly IAlunoRepository _alunoRepository;

        // Injeção de dependência do repositório
        public AlunoController(IAlunoRepository alunoRepository)
        {
            _alunoRepository = alunoRepository;
        }

        // 1. MÉTODO DE PESQUISA (GET)
        // Rota: GET api/aluno
        [HttpGet]
        public async Task<IActionResult> Pesquisar()
        {
            try
            {
                var alunos = await _alunoRepository.PesquisarAlunos();
                return Ok(alunos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno ao buscar alunos.", erro = ex.Message });
            }
        }

        // 2. MÉTODO DE INCLUSÃO (POST)
        // Rota: POST api/aluno
        [HttpPost]
        public async Task<IActionResult> Incluir([FromBody] Aluno novoAluno)
        {
            try
            {
                await _alunoRepository.AdicionarAluno(novoAluno);
                
                // Retorna status 201 (Created) e o objeto criado
                return StatusCode(201, new { mensagem = "Aluno cadastrado com sucesso!", aluno = novoAluno });
            }
            catch (Exception ex)
            {
                // Captura a exceção de "matrícula já existente" lançada pelo repositório
                return BadRequest(new { erro = ex.Message });
            }
        }
    }
}