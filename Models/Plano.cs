namespace CadastroDeBeneficiarios.Models
{
    public class Plano
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nome { get; set; } = string.Empty;
        public string CodigoRegistroAns { get; set; } = string.Empty;
    }
}
