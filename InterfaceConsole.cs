using JogoTextual.Dominio;

namespace JogoTextual
{
    /// <summary>Centraliza a entrada e a saída de texto realizadas pelo console.</summary>
    public class InterfaceConsole
    {        
        /// <summary>Exibe uma mensagem no console.</summary>
        public void ExibirMensagem(string mensagem) => Console.WriteLine(mensagem);

        /// <summary>Exibe informações resumidas do estado atual.</summary>
        public void ExibirEstado(EstadoJogo estado)
        {
            Console.WriteLine();
            Console.WriteLine("==== ESTADO ====");
            Console.WriteLine($"Vidas do Jogador: {estado.VidasJogador}");
            Console.WriteLine($"Vidas do Oponento: {estado.VidasOponente}\n");
            
            if (estado.TurnoDoJogador) {
                Console.WriteLine("A vez é do jogador");
            } else {
                Console.WriteLine("A vez é do oponente");
            }

        }

        /// <summary>Exibe as ações disponíveis.</summary>
        public void ExibirAcoes(IReadOnlyList<AcaoJogo> acoes)
        {
            foreach (AcaoJogo acao in acoes)
            {
                Console.WriteLine($"{acao.Codigo} - {acao.Descricao}");
            }
        }

        public Item ExibirItensJogador(EstadoJogo estado, InterfaceConsole interfaceConsole) {
            List<Item> itens = estado.ItensJogador;

            if (itens.Count == 0) {
                ExibirMensagem("\nVocê não possuí nenhum item.");
                estado.ExibindoItens = false;
            } else {
                ExibirMensagem("\n===== SEUS ITENS ====");
            }


            // criar lista de ações de acordo com os itens
            Dictionary<string, Item> indicesItens = new Dictionary<string, Item>();
            List<AcaoJogo> acoesItens = new List<AcaoJogo>();

            for (int i = 0; i < estado.ItensJogador.Count; i++) {
                Item item = estado.ItensJogador[i];
                AcaoJogo acao = new AcaoJogo($"{i + 1}", $"{item.Nome}: {item.Descricao}");

                acoesItens.Add(acao);
                indicesItens[$"{i + 1}"] = item;
            }

            Console.WriteLine("\n");
            AcaoJogo acaoVoltar = new AcaoJogo("0", "Voltar\n");
            acoesItens.Add(acaoVoltar);

            // Ler opção valida
            Item escolha = null;

            ExibirAcoes(acoesItens);
            string codigoAcao = LerOpcaoValida(acoesItens);

            if (codigoAcao != "0") {
                escolha = indicesItens[codigoAcao];
            }

            estado.ExibindoItens = false;
            Console.WriteLine();
            return escolha;
        }

        public void ExibirItensOponente(EstadoJogo estado, InterfaceConsole interfaceConsole) {
            List<Item> itens = estado.ItensOponente;
            
            if (itens.Count == 0) {
                ExibirMensagem("\nO oponente não possuí nenhum item.");
                estado.ExibindoItens = false;
            } else {
                ExibirMensagem("\n===== ITENS DO OPONENTE ====");
            }

            // exibir cada item do oponente
            for (int i = 0; i < itens.Count; i++) {
                Item item = itens[i];
                ExibirMensagem($"{item.Nome}: {item.Descricao}");
            }

            List<AcaoJogo> acoesItens = new List<AcaoJogo>();
            AcaoJogo acaoVoltar = new AcaoJogo("0", "Voltar\n");
            acoesItens.Add(acaoVoltar);

            // Ler opção valida
            ExibirAcoes(acoesItens);
            string codigoAcao = LerOpcaoValida(acoesItens);

            estado.ExibindoItens = false;
            Console.WriteLine();
        }

        /// <summary>Lê repetidamente até receber o código de uma ação disponível.</summary>
        public string LerOpcaoValida(IReadOnlyList<AcaoJogo> acoes)
        {
            while (true)
            {
                Console.Write("Ação: ");
                string entrada = Console.ReadLine()?.Trim() ?? string.Empty;

                foreach (AcaoJogo acao in acoes)
                {
                    if (entrada == acao.Codigo)
                    {
                        return entrada;
                    }
                }

                Console.WriteLine("Opção inválida. Escolha um dos códigos apresentados.");
            }
        }
    }
}
