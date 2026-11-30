namespace JogoTextual.Dominio
{
    /// <summary>
    /// Representa a IA do oponente. Cuida da memória, itens e de toma de decisões
    /// </summary>
    public class OponenteIA
    {
        public List<int> CartuchosConhecidos { get; set; } = new List<int>();
        
        public void NovoRound() {
            CartuchosConhecidos.Clear();
        }

        public bool TemItem(EstadoJogo estado, string itemNome) {
            foreach (var item in estado.ItensOponente) {
                if (item.Nome == itemNome) {
                    return true;
                    break;
                }
            }

            return false;
        }

        public string AchaQueAtira(EstadoJogo estado, bool sabe) {
            string codigoAcao = "1";

            // Ver se tem uma serra
            bool temSerra = TemItem(estado, "Serra");

            if (temSerra) {
                codigoAcao = "Serra";
                return codigoAcao;
            }

            return codigoAcao;
        }

        public string AchaQueNaoAtira(EstadoJogo estado, bool sabe) {
            string codigoAcao = "2";

            if (!sabe) {
                // Ver se tem uma lupa
                bool temLupa = TemItem(estado, "Lupa");

                if (temLupa) {
                    codigoAcao = "Lupa";
                    return codigoAcao;
                }

                // Ver se tem cerveja
                bool temCerveja = TemItem(estado, "Cerveja");

                if (temCerveja) {
                    codigoAcao = "Cerveja";
                    return codigoAcao;
                }

                // Ver se tem celular
                bool temCelular = TemItem(estado, "Celular");

                if (temCelular) {
                    codigoAcao = "Celular";
                    return codigoAcao;
                }
            } else {
                // Ver se tem um invertedor
                bool temInvertedor = TemItem(estado, "Invertedor");

                if (temInvertedor) {
                    codigoAcao = "Invertedor";
                    return codigoAcao;
                }
            }

            return codigoAcao;
        }

        public string TomarDecisao(EstadoJogo estado) {
            Random rand = new Random();
            string codigoAcao = "-1";

            // Se tiver sem a vida cheia, ver se tem itens para curar
            if (estado.VidasOponente < 4) {
                bool temCigarro = TemItem(estado, "Cigarro");

                if (temCigarro) {
                    codigoAcao = "Cigarro";
                    return codigoAcao;
                } else {
                    // Ver se tem 2 vidas ou mais e arriscar com remédio
                    if (estado.VidasOponente > 1) {
                        bool temRemedio = TemItem(estado, "Remédio Vencido");

                        if (temRemedio) {
                            codigoAcao = "Remédio Vencido";
                            return codigoAcao;
                        }
                    }
                }
            } 

            // Logica de decisão do oponente
            bool sabeCartuchoAtual = CartuchosConhecidos.Contains(estado.CartuchoAtual);

            if (estado.CartuchosReais == 0 || estado.CartuchosVazios == 0) {
                sabeCartuchoAtual = true;
            }

            // Verificar se o oponenete sabe qual é o cartucho atual
            if (sabeCartuchoAtual) {
                bool cartuchoReal = estado.CartuchosCarregados[estado.CartuchoAtual];

                if (cartuchoReal) {
                    string decisao = AchaQueAtira(estado, sabeCartuchoAtual);
                    return decisao;
                } else {
                    string decisao = AchaQueNaoAtira(estado, sabeCartuchoAtual);
                    return decisao;
                }
            }

            // Se há mais cartuchos reais que falsos, atirar no jogador
            if (estado.CartuchosReais > estado.CartuchosVazios) {
                string decisao = AchaQueAtira(estado, sabeCartuchoAtual);
                return decisao;
            }

            // Se há mais cartuchos falsos que reais, atirar em si mesmo
            if (estado.CartuchosVazios > estado.CartuchosReais) {
                string decisao = AchaQueNaoAtira(estado, sabeCartuchoAtual);
                return decisao;
            }

            // Se a quantia de cartuchos reais e falsos forem iguais, decidir aleatoriamente
            if (estado.CartuchosVazios == estado.CartuchosReais) {
                // Ver se tem uma lupa
                bool temLupa = TemItem(estado, "Lupa");

                if (temLupa) {
                    codigoAcao = "Lupa";
                    return codigoAcao;
                }

                // Ver se tem cerveja
                bool temCerveja = TemItem(estado, "Cerveja");

                if (temCerveja) {
                    codigoAcao = "Cerveja";
                    return codigoAcao;
                }

                // Ver se tem celular
                bool temCelular = TemItem(estado, "Celular");

                if (temCelular) {
                    codigoAcao = "Celular";
                    return codigoAcao;
                }

                if (rand.Next(0, 2) == 1)  {
                    codigoAcao = "1";
                } else {
                    codigoAcao = "2";
                }
            }

            return codigoAcao;
        }

        // se nao tem todas as vidas, ver se tem heal
        // se for atirar no jogador, ver se tem serra
    }
}
