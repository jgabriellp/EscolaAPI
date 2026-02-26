using EscolaAPI.Dtos.Relatorio;
using EscolaAPI.Model;
using EscolaAPI.Repositories.Interfaces;
using EscolaAPI.Services.Interfaces;

namespace EscolaAPI.Services
{
    public class RelatorioDesenvolvimentoService : IRelatorioDesenvolvimentoService
    {
        private readonly IRelatorioDesenvolvimentoRepository _relatorioRepo;
        private readonly IAlunoRepository _alunoRepo;

        public RelatorioDesenvolvimentoService(
            IRelatorioDesenvolvimentoRepository relatorioRepo,
            IAlunoRepository alunoRepo)
        {
            _relatorioRepo = relatorioRepo;
            _alunoRepo = alunoRepo;
        }

        public async Task<IEnumerable<RelatorioDesenvolvimentoDto>> GetByAlunoAsync(int alunoId, int ano)
        {
            var relatorios = await _relatorioRepo.GetByAlunoAsync(alunoId, ano);
            return relatorios.Select(r => MapToDto(r));
        }

        public async Task<RelatorioDesenvolvimentoDto?> GetByAlunoEBimestreAsync(int alunoId, int ano, int bimestre)
        {
            var relatorio = await _relatorioRepo.GetByAlunoEBimestreAsync(alunoId, ano, bimestre);
            return relatorio == null ? null : MapToDto(relatorio);
        }

        public async Task<IEnumerable<RelatorioDesenvolvimentoDto>> GetByTurmaEBimestreAsync(int turmaId, int ano, int bimestre)
        {
            var relatorios = await _relatorioRepo.GetByTurmaEBimestreAsync(turmaId, ano, bimestre);
            return relatorios.Select(r => MapToDto(r));
        }

        public async Task<RelatorioDesenvolvimentoDto> SalvarAsync(SalvarRelatorioDto dto)
        {
            if (dto.Bimestre < 1 || dto.Bimestre > 4)
                throw new ArgumentException("Bimestre deve ser entre 1 e 4.");

            var aluno = await _alunoRepo.GetByIdAsync(dto.AlunoId)
                ?? throw new KeyNotFoundException("Aluno não encontrado.");

            // Upsert: atualiza se já existe para aquele bimestre
            var existente = await _relatorioRepo.GetByAlunoEBimestreAsync(dto.AlunoId, dto.Ano, dto.Bimestre);

            if (existente != null)
            {
                existente.Descricao = dto.Descricao;
                await _relatorioRepo.UpdateAsync(existente);
                await _relatorioRepo.SaveChangesAsync();
                return MapToDto(existente, aluno.Nome);
            }

            var relatorio = new RelatorioDesenvolvimento
            {
                AlunoId = dto.AlunoId,
                Ano = dto.Ano,
                Bimestre = dto.Bimestre,
                Descricao = dto.Descricao
            };

            await _relatorioRepo.AddAsync(relatorio);
            await _relatorioRepo.SaveChangesAsync();
            return MapToDto(relatorio, aluno.Nome);
        }

        public async Task<bool> DeletarAsync(int id)
        {
            var relatorio = await _relatorioRepo.GetByIdAsync(id);
            if (relatorio == null) return false;

            await _relatorioRepo.DeleteAsync(relatorio);
            await _relatorioRepo.SaveChangesAsync();
            return true;
        }

        private static RelatorioDesenvolvimentoDto MapToDto(RelatorioDesenvolvimento r, string? nomeAluno = null) => new()
        {
            Id = r.Id,
            AlunoId = r.AlunoId,
            AlunoNome = nomeAluno ?? r.Aluno?.Nome ?? string.Empty,
            Ano = r.Ano,
            Bimestre = r.Bimestre,
            Descricao = r.Descricao
        };
    }
}
