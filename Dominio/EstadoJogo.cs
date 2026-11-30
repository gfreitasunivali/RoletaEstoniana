using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace JogoTextual.Dominio
{
    /// <summary>Representa informações mutáveis que descrevem a situação atual do jogo.</summary>
    public class EstadoJogo
    {
        // Jogo
        public int Round { get; private set; } = 0;
        public int Turno { get; private set; } = 1;
        public bool TurnoDoJogador { get; private set; } = true;
        public bool Vitoria { get; private set; } = false;
        public bool PartidaEncerrada { get; set; }

        // Arma e Cartuchos
        public bool[] CartuchosCarregados { get; set; } = {};
        public int CartuchosReais { get; set; } = 0;
        public int CartuchosVazios { get; set; } = 0;
        public int CartuchoAtual { get; private set; } = 0;
        public bool ArmaSerrada { get; set; } = false;
        
        // Vidas e Itens
        public int VidasJogador { get; set; } = 4;
        public int VidasOponente { get; set; } = 4;

        public List<Item> ItensJogador { get; set; } = new List<Item>();
        public List<Item> ItensOponente { get; set; } = new List<Item>();
        public bool ExibindoItens { get; set; } = false;
        public bool EscolhaFeita { get; set; } = false;
        
        // Funções
        public void CalcularCartuchos(int quantidade) {
            // calcular quantos cartuchos serão reais
            Random rand = new Random();
            
            CartuchosReais = rand.Next(2, quantidade);
            CartuchosReais = (int)(Math.Floor(CartuchosReais * 0.5));

            CartuchosVazios = quantidade - CartuchosReais;

            // criar array de cartuchos
            CartuchosCarregados = new bool[quantidade];

            // distribuir aleatoriamente os cartuchos reais
            int colocados = 0;

            while (colocados < CartuchosReais) {
                int posicao = rand.Next(quantidade);

                if (!CartuchosCarregados[posicao]) {
                    CartuchosCarregados[posicao] = true;
                    colocados++;
                }
            }
        }

        public bool RemoverCartuchoAtual() {
            if (CartuchoAtual >= CartuchosCarregados.Length) {
                return false;
            }

            bool cartuchoReal = CartuchosCarregados[CartuchoAtual];
            if (cartuchoReal) {
                CartuchosReais--;
            } else {
                CartuchosVazios--;
            }

            CartuchoAtual++;
            return cartuchoReal;
        }

        public void CarregarArma(int quantidade) {
            CalcularCartuchos(quantidade);
            CartuchoAtual = 0;
        }

        public bool Disparar(bool jogadorAlvo, bool atirouEmSiMesmo) {
            bool cartuchoReal = CartuchosCarregados[CartuchoAtual];

            if (cartuchoReal) {
                // Se atirou, independente de quem atingir, troca a vez
                if (jogadorAlvo) {
                    VidasJogador--;

                    if (ArmaSerrada) {
                        VidasJogador--;
                    }
                } else {
                    VidasOponente--;

                    if (ArmaSerrada) {
                        VidasOponente--;
                    }
                }

                TurnoDoJogador = !TurnoDoJogador;
            } else {
                // Se não atirou em si mesmo e o cartucho era vazio, troca a vez
                if (!atirouEmSiMesmo) {
                    TurnoDoJogador = !TurnoDoJogador;
                }
            }

            ArmaSerrada = false;
            RemoverCartuchoAtual();
            return cartuchoReal;
        }

        /// <summary>Marca o estado como encerrado.</summary>
        public void NovoRound() {
            Round++;
        } 
        public void EncerrarPartida(bool vitoria) {
            PartidaEncerrada = true;
            Vitoria = vitoria;
        } 
    }
}
