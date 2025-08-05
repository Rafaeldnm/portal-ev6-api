using System;
using System.Collections.Generic;

namespace Portal.EV6.Dominio.GestaoOrcamentaria.Entidades
{
    public class Atividade
    {
        public int Id { get; set; }
        public string NomeAtividade { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Ficha { get; set; } = string.Empty;
        public decimal OrcamentoInicial { get; set; }
        public decimal OrcamentoAtualizado { get; set; }
        public decimal PrevisaoGastosAno { get; set; }
        public decimal DiferencaPrevista { get; set; }
        public string Classificacao { get; set; } = string.Empty; // 'Midia' | 'Obrigatorio'
        public string Historico { get; set; } = string.Empty;
        public string Fornecedor { get; set; } = string.Empty;
        public decimal GastoTotalAno { get; set; }
        public virtual ICollection<Elemento> Elementos { get; set; } = new List<Elemento>();

        public DateTime DataCriacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public Atividade()
        {
            DataCriacao = DateTime.UtcNow;
        }

        public void AtualizarDataAtualizacao()
        {
            DataAtualizacao = DateTime.UtcNow;
        }
    }

    public class Elemento
    {
        public int Id { get; set; }
        public int AtividadeId { get; set; }
        public Atividade Atividade { get; set; } = null!;
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Ficha { get; set; } = string.Empty;
        public string Recurso { get; set; } = string.Empty;
        public decimal OrcamentoInicial { get; set; }
        public decimal OrcamentoAtualizado { get; set; }
        public decimal PrevisaoGastosAno { get; set; }
        public decimal DiferencaPrevistaAno { get; set; }
        public virtual ICollection<Item> Itens { get; set; } = new List<Item>();
    }

    public class Item
    {
        public int Id { get; set; }
        public int ElementoId { get; set; }
        public Elemento Elemento { get; set; } = null!;
        public string Descricao { get; set; } = string.Empty;
        public string TipoGasto { get; set; } = string.Empty; // 'Obrigatório' | 'Importante' | 'Outros'
        public string Classificacao { get; set; } = string.Empty; // 'Midia' | 'Outros'
        public string Historico { get; set; } = string.Empty;
        public string Fornecedor { get; set; } = string.Empty;
        public string Fonte { get; set; } = string.Empty;
        public Valor Valor { get; set; } = new Valor();
    }

    public class Valor
    {
        public decimal Total { get; set; }
        public decimal PeriodosAnteriores { get; set; }
        public decimal Janeiro { get; set; }
        public decimal Fevereiro { get; set; }
        public decimal Marco { get; set; }
        public decimal Abril { get; set; }
        public decimal Maio { get; set; }
        public decimal Junho { get; set; }
        public decimal Julho { get; set; }
        public decimal Agosto { get; set; }
        public decimal Setembro { get; set; }
        public decimal Outubro { get; set; }
        public decimal Novembro { get; set; }
        public decimal Dezembro { get; set; }
    }
}
