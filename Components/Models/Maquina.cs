namespace NovoControle.Components.Models
{
    
    public class Maquina
    {
        public int Id { get; set; }

        public string Patrimonio { get; set; } = string.Empty;

        public string? ServiceTag { get; set; }

        public string? Hostname { get; set; }

        public string Tipo { get; set; } = string.Empty;

        public string Setor { get; set; } = string.Empty;

        public string Modelo { get; set; } = string.Empty;

        public string Unidade { get; set; } = string.Empty;

        public string Usuario { get; set; } = string.Empty;

        public DateTime DataCadastro { get; set; }

        public string? Observacao { get; set; }

        public DateTime? DataUltimaAtualizacao { get; set; }

        public bool Ativo { get; set; } = true;

        public string Analista { get; set; } = string.Empty;

        public string Acessorios { get; set; } = string.Empty;

        public int QuantidadeMonitores { get; set; } = 0;

    }
}