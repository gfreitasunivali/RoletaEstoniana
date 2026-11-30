using JogoTextual.Dominio;

namespace JogoTextual
{
    /// <summary>
    /// Reúne regras simples que transformam ações em consequências sobre o estado.
    /// </summary>
    public class RegrasJogo
    {
        // Criar itens e descrições
        public List<Item> Itens { get; } = new List<Item>
        {
            new Item("Cerveja", "Descarta o cartucho atual."),
            new Item("Lupa", "Descubra qual o tipo do cartucho atual."),
            new Item("Remédio Vencido", "Faz com que você ou ganhe ou perca uma vida."),
            new Item("Cigarro", "Faz com que ganhe uma vida."),
            new Item("Invertedor", "Muda o tipo do cartucho atualmente carregado."),
            new Item("Celular", "Uma voz dirá o tipo de um cartucho aleatório."),
            new Item("Serra", "Corte o cano da arma, causa dano em dobro."),
        };

        public int MaximoCartuchos = 8;
        public int MaximoItens = 8;
        Random rand = new Random();

        public void Aplicar(string codigoAcao, EstadoJogo estado, InterfaceConsole interfaceConsole) {
            bool jogador = estado.TurnoDoJogador;

            // Atirar no oponente
            if (codigoAcao == "1") {
                if (jogador) {
                    interfaceConsole.ExibirMensagem("O jogador mira a arma no oponente.");
                } else {
                    interfaceConsole.ExibirMensagem("O oponente mira a arma no jogador.");
                }

                // Esperar 2 segundos para melhor legibilidade
                Thread.Sleep(2000);

                // Disparar arma e mostrar resultado
                bool real = estado.Disparar(!jogador, false);

                if (real) {
                    interfaceConsole.ExibirMensagem("A arma dispara.");

                    if (jogador) {
                        Estatisticas.CartuchosDisparados++;
                        Estatisticas.Acertos++;
                    }
                } else {
                    interfaceConsole.ExibirMensagem("A arma não dispara.");
                }

                // Esperar 2 segundos para melhor legibilidade
                Thread.Sleep(2000);
            }

            // Atirar em si mesmo
            if (codigoAcao == "2") {
                if (jogador) {
                    interfaceConsole.ExibirMensagem("O jogador aponta a arma para si mesmo.");
                } else {
                    interfaceConsole.ExibirMensagem("O oponente aponta a arma para si mesmo.");
                }

                // Esperar 2 segundos para melhor legibilidade
                Thread.Sleep(2000);

                // Disparar arma e mostrar resultado
                bool real = estado.Disparar(jogador, true);

                if (real) {
                    interfaceConsole.ExibirMensagem("A arma dispara.");

                    if (jogador) {
                        Estatisticas.CartuchosDisparados++;
                        Estatisticas.Suicidios++;
                    }
                } else {
                    interfaceConsole.ExibirMensagem("A arma não dispara.");
                }

                // Esperar 2 segundos para melhor legibilidade
                Thread.Sleep(2000);
            }
        }

        public void AplicarItem(string item, EstadoJogo estado, InterfaceConsole interfaceConsole, OponenteIA oponenteIA) {

            if (item == "Cerveja") {
                bool cartuchoReal = estado.RemoverCartuchoAtual();

                if (cartuchoReal) {
                    if (estado.TurnoDoJogador) {
                        interfaceConsole.ExibirMensagem("Você vira a cerveja e um cartucho real foi ejetado da arma.");
                        Estatisticas.MLsCervejaBebidos += 330;
                    } else {
                        interfaceConsole.ExibirMensagem("O oponente vira a cerveja e um cartucho real foi ejetado da arma.");
                    }
                    
                } else {
                    if (estado.TurnoDoJogador) {
                        interfaceConsole.ExibirMensagem("Você vira a cerveja e um cartucho vazio foi ejetado da arma.");
                        Estatisticas.MLsCervejaBebidos += 330;
                    } else {
                        interfaceConsole.ExibirMensagem("O oponente vira a cerveja e um cartucho vazio foi ejetado da arma.");
                    }
                }
            }

            if (item == "Lupa") {
                bool cartuchoReal = estado.CartuchosCarregados[estado.CartuchoAtual];

                if (estado.TurnoDoJogador) {
                    if (cartuchoReal) {
                        interfaceConsole.ExibirMensagem("Você vê um cartucho real carregado.");
                    } else {
                        interfaceConsole.ExibirMensagem("Você vê um cartucho vazio carregado.");
                    }
                } else {
                     interfaceConsole.ExibirMensagem("O oponente quebra a lupa na mesa e vê o cartucho carregado.");
                     oponenteIA.CartuchosConhecidos.Add(estado.CartuchoAtual);
                }
            }
            if (item == "Cigarro") {
                if (estado.TurnoDoJogador) {
                    estado.VidasJogador++;

                    if (estado.VidasJogador > 4) {
                        estado.VidasJogador = 4;
                    }

                    interfaceConsole.ExibirMensagem("Você fuma um cigarro. Você ganhou uma vida.");
                    Estatisticas.CigarrosFumados++;
                } else {
                    estado.VidasOponente++;

                    if (estado.VidasOponente > 4) {
                        estado.VidasOponente = 4;
                    }

                    interfaceConsole.ExibirMensagem("O oponente fuma um cigarro. Ele ganha uma vida.");
                }

            }

            if (item == "Remédio Vencido") {
                if (rand.Next(0, 2) == 1) {
                    if (estado.TurnoDoJogador) {
                        estado.VidasJogador--;
                        
                        interfaceConsole.ExibirMensagem("Você toma uma pilula e sua cabeça começa a doer.");
                        interfaceConsole.ExibirMensagem("Você perdeu uma vida.");
                    } else {
                        estado.VidasOponente--;

                        interfaceConsole.ExibirMensagem("O oponente toma uma pilula e imediatamente vomita.");
                        interfaceConsole.ExibirMensagem("O oponente perde uma vida.");
                    }
                } else {
                    if (estado.TurnoDoJogador) {
                        estado.VidasJogador++;
                        interfaceConsole.ExibirMensagem("Você toma uma pilula e se sente menos nervoso.");
                        interfaceConsole.ExibirMensagem("Você ganhou uma vida.");

                        estado.VidasJogador++;

                        if (estado.VidasJogador > 4) {
                            estado.VidasJogador = 4;
                        }
                    } else {
                        interfaceConsole.ExibirMensagem("O oponente toma uma pilula e sorri.");
                        interfaceConsole.ExibirMensagem("O oponente ganha uma vida.");

                        estado.VidasOponente++;

                        if (estado.VidasOponente > 4) {
                            estado.VidasOponente = 4;
                        }
                    }
                }
            }

            if (item == "Invertedor") {
                estado.CartuchosCarregados[estado.CartuchoAtual] = !estado.CartuchosCarregados[estado.CartuchoAtual];
                
                if (estado.CartuchosCarregados[estado.CartuchoAtual]) {
                    estado.CartuchosReais++;
                    estado.CartuchosVazios--;
                } else {
                    estado.CartuchosReais--;
                    estado.CartuchosVazios++;
                }

                if (estado.TurnoDoJogador) {
                    interfaceConsole.ExibirMensagem("O cartucho atual foi invertido.\n");
                } else {
                    interfaceConsole.ExibirMensagem("O oponente usa um invertedor, o cartucho atual foi invertido..\n");
                    oponenteIA.CartuchosConhecidos.Add(estado.CartuchoAtual);
                }
            }

            if (item == "Celular") {
                int cartucho = rand.Next(estado.CartuchoAtual, estado.CartuchosCarregados.Length);

                if (estado.TurnoDoJogador) {
                    bool cartuchoReal = estado.CartuchosCarregados[cartucho];
                    interfaceConsole.ExibirMensagem("Você liga para um contato salvo no celular, alguém atende e uma voz estranha diz: ");

                    if (cartuchoReal) {
                        interfaceConsole.ExibirMensagem($"...cartucho número {cartucho + 1}... é real...");
                    } else {
                        interfaceConsole.ExibirMensagem($"...cartucho número {cartucho + 1}... é falso...");
                    }
                } else {
                    interfaceConsole.ExibirMensagem("O oponente liga para alguem. Em seguida, parte o celular ao meio.");
                    oponenteIA.CartuchosConhecidos.Add(cartucho);
                }
            }

            if (item == "Serra") {
                estado.ArmaSerrada = true;
                if (estado.TurnoDoJogador) {
                    interfaceConsole.ExibirMensagem("Você serra o cano da arma.");
                } else {
                    interfaceConsole.ExibirMensagem("O oponente serra o cano da arma.");
                }

                interfaceConsole.ExibirMensagem("O próximo cartucho, caso real, causará dano duplo.");
            }

        }
    }
}
