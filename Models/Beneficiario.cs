using CadastroDeBeneficiarios.Enums;

namespace CadastroDeBeneficiarios.Models
{
    public class Beneficiario
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string NameCompleto { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public DateTime DataNascimento {  get; set; }
        public StatusBeneficiarios Status { get; set; } = StatusBeneficiarios.Ativo;
        public Guid PlanoId { get; set; }
        public DateTime DataCadastro { get; set; } = DateTime.Now;
    }
}
