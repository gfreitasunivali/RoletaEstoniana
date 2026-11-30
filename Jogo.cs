using JogoTextual.Dominio;

namespace JogoTextual
{
    /// <summary>Coordena o ciclo principal do jogo textual.</summary>
    public class Jogo
    {
        private readonly EstadoJogo estado = new EstadoJogo();
        private readonly InterfaceConsole interfaceConsole = new InterfaceConsole();
        private readonly RegrasJogo regras = new RegrasJogo();
        private readonly PersistenciaJogo persistencia = new PersistenciaJogo();

        private readonly List<AcaoJogo> acoes = new List<AcaoJogo>
        {
            new AcaoJogo("1", "Atirar no oponente"),
            new AcaoJogo("2", "Atirar em si mesmo"),
            new AcaoJogo("3", "Usar item"),
            new AcaoJogo("4", "Ver itens do oponente"),
        };

        private readonly OponenteIA oponenteIA = new OponenteIA();

        /// <summary>Executa ciclos sucessivos até que o estado seja encerrado.</summary>
        public void Executar()
        {
            interfaceConsole.ExibirMensagem("ROLETA ESTONIANA\n");
            persistencia.Salvar();
            persistencia.Carregar();

            while (!estado.PartidaEncerrada)
            {
                estado.NovoRound();

                // Gerar novos cartuchos
                Random rand = new Random();
                
                int quantidadeDeCartuchos = rand.Next(2, regras.MaximoCartuchos);
                estado.CarregarArma(quantidadeDeCartuchos);

                // TEMPORARIO //
                // Dar dois itens ao jogador
                if (estado.ItensJogador.Count < regras.MaximoItens) {
                    Item itemAleatorio = regras.Itens[rand.Next(regras.Itens.Count)];
                    estado.ItensJogador.Add(itemAleatorio);
                }

                if (estado.ItensJogador.Count < regras.MaximoItens) {
                    Item itemAleatorio = regras.Itens[rand.Next(regras.Itens.Count)];
                    estado.ItensJogador.Add(itemAleatorio);
                }

                // Dar dois itens ao oponente
                if (estado.ItensOponente.Count < regras.MaximoItens) {
                    Item itemAleatorio = regras.Itens[rand.Next(regras.Itens.Count)];
                    estado.ItensOponente.Add(itemAleatorio);
                }

                if (estado.ItensOponente.Count < regras.MaximoItens) {
                    Item itemAleatorio = regras.Itens[rand.Next(regras.Itens.Count)];
                    estado.ItensOponente.Add(itemAleatorio);
                }

                // Começar rodada
                interfaceConsole.ExibirMensagem($"==== ROUND {estado.Round} ====");
                interfaceConsole.ExibirMensagem($"Foram inserdios {quantidadeDeCartuchos} cartuchos na arma em uma ordem aleatória.\nCartuchos Reais: {estado.CartuchosReais}\nCartuchos Vazios: {estado.CartuchosVazios}");

                // Esperar 2 segundos para melhor legibilidade
                Thread.Sleep(2000);

                while (estado.CartuchoAtual < estado.CartuchosCarregados.Length && !estado.PartidaEncerrada) {
                    // LOGICA DE ROUND
                    string codigoAcao = "-1";

                    if (estado.TurnoDoJogador) {
                        while (!estado.EscolhaFeita) {
                            // Exibir menu de decisões
                            // Checar se ainda houveram mortes ou acabaram os cartuchos após usar itens
                            if (estado.CartuchoAtual >= estado.CartuchosCarregados.Length) {
                                break;
                            }

                            // Jogador morreu
                            if (estado.VidasJogador <= 0) {
                                estado.EncerrarPartida(false);
                                break;
                            }

                            interfaceConsole.ExibirEstado(estado);
                            interfaceConsole.ExibirAcoes(acoes);
                            codigoAcao = interfaceConsole.LerOpcaoValida(acoes);

                            // Exibir itens do jogador
                            if (codigoAcao == "3") {
                                estado.ExibindoItens = true;

                                while (estado.ExibindoItens) {
                                    Item item = interfaceConsole.ExibirItensJogador(estado, interfaceConsole);
                                    if (item != null) {
                                        regras.AplicarItem(item.Nome, estado, interfaceConsole, oponenteIA);
                                        estado.ItensJogador.Remove(item);
                                    }
                                }

                            } 

                            // Exibir itens do oponente
                            if (codigoAcao == "4") {
                                estado.ExibindoItens = true;

                                while (estado.ExibindoItens) {
                                    interfaceConsole.ExibirItensOponente(estado, interfaceConsole);
                                }

                            }

                            // Caso alguma ação (sem ser ver os itens) for realizada, aplicar regra
                            if (codigoAcao != "3" && codigoAcao != "4") {
                                estado.EscolhaFeita = true;
                                break;
                            }
                        }
                    } else {
                       while (!estado.EscolhaFeita) {
                            interfaceConsole.ExibirEstado(estado);
                            codigoAcao = oponenteIA.TomarDecisao(estado);

                            // Esperar 2 segundos para melhor legibilidade
                            Thread.Sleep(2000);

                            // Caso alguma não tenha atirado em si mesmo nem no jogador, aplicar item
                            if (codigoAcao != "1" && codigoAcao != "2") {
                                regras.AplicarItem(codigoAcao, estado, interfaceConsole, oponenteIA);

                                foreach (var item in estado.ItensOponente) {
                                    if (item.Nome == codigoAcao) {
                                        estado.ItensOponente.Remove(item);
                                        break;
                                    }
                                }
                                
                            } else {
                                estado.EscolhaFeita = true;
                                break;
                            }

                            // Esperar 2 segundos para melhor legibilidade
                            Thread.Sleep(2000);
                        }
                    }

                    // Aplicar decisão
                    interfaceConsole.ExibirMensagem($"\n==== AÇÃO ====");
                    regras.Aplicar(codigoAcao, estado, interfaceConsole);
                    estado.EscolhaFeita = false;

                    // Verificar condições de encerramento
                    // Jogador morreu
                    if (estado.VidasJogador <= 0) {
                        estado.EncerrarPartida(false);
                    }

                    // Oponente morreu
                    if (estado.VidasOponente <= 0) {
                        estado.EncerrarPartida(true);
                    }
                }

                if (!estado.PartidaEncerrada) {
                    interfaceConsole.ExibirMensagem("\nTodos os cartuchos foram esgotados, começando novo round.\n");

                    // Esperar 2 segundos para melhor legibilidade
                    Thread.Sleep(2000);
                }
            }

            interfaceConsole.ExibirMensagem("\n==== FIM DE JOGO ====");
            persistencia.Salvar();

            if (estado.Vitoria) {
                interfaceConsole.ExibirMensagem("Você venceu");
                Estatisticas.PartidasGanhas++;
            } else {
                interfaceConsole.ExibirMensagem("Você perdeu");
            }

            // Exibir estatisticas
            interfaceConsole.ExibirMensagem("\n==== ESTATÍSTICAS ====");
            interfaceConsole.ExibirMensagem($"Cartuchos disparados: {Estatisticas.CartuchosDisparados}");
            interfaceConsole.ExibirMensagem($"Acertos: {Estatisticas.Acertos}");
            interfaceConsole.ExibirMensagem($"Suicídios: {Estatisticas.Suicidios}");
            interfaceConsole.ExibirMensagem($"Total de Cerveja consumido: {Estatisticas.MLsCervejaBebidos}ml");
            interfaceConsole.ExibirMensagem($"Cigarros fumados: {Estatisticas.CigarrosFumados}");
            interfaceConsole.ExibirMensagem($"Partidas ganhas: {Estatisticas.PartidasGanhas}");
        }
    }
}
