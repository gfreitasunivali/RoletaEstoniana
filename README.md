# Roleta Estoniana - M3

**Integrante:** Guilherme de Freitas Dauer

## 1. Resumo da proposta

**Roleta Estoniana** é um jogo textual inspirado em *Buckshot Roulette*, criado por *Mike Klubnika*, no qual o jogador enfrenta um adversário controlado pelo programa.

A partida utiliza uma escopeta carregada com cartuchos reais e vazios. O jogador deve decidir quando atirar no adversário, quando atirar em si mesmo e quando utilizar seus itens.

O objetivo é reduzir a vida do adversário a zero antes que a própria vida chegue a zero.

## 2. Objetivo do jogador e comandos básicos

O objetivo é vencer o adversário utilizando os cartuchos e itens disponíveis.

Durante seu turno, o jogador pode escolher entre quatro ações:

- **1 - Atirar no oponente**
- **2 - Atirar em si mesmo**
- **3 - Usar item**
- **4 - Ver itens do oponente**

Ao escolher usar um item, o jogador pode selecionar um dos itens disponíveis no inventário. O adversário também utiliza itens e toma suas próprias decisões durante a partida.

## 3. Requisitos e execução do projeto

O projeto foi desenvolvido em C# com **.NET 9.0**.

Para executar o projeto a partir de uma cópia limpa, é necessário ter o SDK do .NET 9.0 instalado.

Depois de clonar o repositório, abra o terminal na pasta que contém o arquivo `JogoTextual.csproj` e execute:

```powershell
dotnet restore
dotnet build
dotnet run
```

## 4. Mudanças da M2 para a M3

Na M2, o adversário possuía uma lógica simples de decisão e apenas o jogador utilizava itens. O sistema de estatísticas e salvamento também ainda não estava integrado à partida.

Na M3, foram feitas as seguintes melhorias:

- **Uso de itens pelo adversário:** o adversário agora pode receber e utilizar seus próprios itens durante a partida.
- **Inteligência artificial do adversário:** foi criada uma lógica mais completa para decidir quando atirar e quando utilizar itens.
- **Salvamento de estatísticas:** o sistema agora salva e carrega as estatísticas do jogador, permitindo manter esses dados entre partidas.

Essas mudanças foram incluídas na implementação e podem ser observadas durante as partidas e na exibição das estatísticas ao final do jogo.

## 5. Principais classes e responsabilidades

O código foi dividido em classes com funções diferentes:

- **Program:** inicia o programa e cria a partida.
- **Jogo:** controla o ciclo da partida, os turnos e as rodadas.
- **EstadoJogo:** guarda as informações atuais, como vidas, cartuchos, itens e turno.
- **RegrasJogo:** aplica as regras dos disparos e os efeitos dos itens.
- **OponenteIA:** controla as decisões do adversário, incluindo os disparos e o uso de itens.
- **InterfaceConsole:** exibe informações e recebe as escolhas do jogador.
- **AcaoJogo:** representa as opções disponíveis nos menus.
- **Item:** guarda o nome e a descrição dos itens.
- **PersistenciaJogo:** salva e carrega as estatísticas do jogador em formato JSON.
- **Estatisticas:** classe estática que mantém os dados da partida e as informações exibidas ao jogador no final do jogo.

## 6. Estado representado em código

O estado da partida guarda as principais informações necessárias para o funcionamento do jogo:

- Vida do jogador e do adversário.
- Cartuchos restantes.
- Quantidade de cartuchos reais e vazios.
- Itens disponíveis para o jogador e para o adversário.
- Turno atual.
- Rodada atual.

Os cartuchos são armazenados em um array de valores booleanos. O valor *true* representa um cartucho real e *false* representa um cartucho vazio.

Os itens são armazenados em listas separadas para o jogador e o adversário. Cada participante possui seu próprio inventário.

As estatísticas são mantidas separadamente do estado da partida e armazenadas pela classe **Estatisticas**.

## 7. Descrição do ciclo atual do jogo

A partida começa com quatro vidas para cada participante e com o turno do jogador.

No início de cada rodada, o programa define a quantidade de cartuchos, distribui os cartuchos aleatoriamente e entrega itens aos participantes, respeitando o limite de seus inventários.

Durante seu turno, o jogador pode atirar no adversário, atirar em si mesmo ou utilizar um item. Depois de usar um item, pode voltar ao menu e escolher outra ação.

No turno do adversário, a inteligência artificial analisa a situação da partida e decide entre realizar um disparo ou utilizar um item.

Após cada ação, o jogo atualiza as vidas, os cartuchos, os itens e o turno. Se algum participante chegar a zero de vida, a partida termina. Caso todos os cartuchos sejam utilizados sem um vencedor, uma nova rodada começa.

Ao final da partida, as estatísticas são atualizadas, salvas e exibidas ao jogador.

### Fluxograma da partida

O fluxograma abaixo representa o ciclo atual do jogo, incluindo as decisões do adversário e a atualização das estatísticas ao final da partida.

```mermaid
flowchart TD
    A[Iniciar jogo] --> B[Carregar estatísticas]
    B --> C[Preparar rodada]
    C --> D[Sortear e carregar cartuchos]
    D --> E[Distribuir itens]
    E --> F{Ainda há cartuchos e a partida não terminou?}
    F -- Não --> G{Partida encerrada?}
    G -- Sim --> H[Atualizar estatísticas]
    H --> I[Salvar estatísticas]
    I --> J[Exibir resultado e estatísticas]
    G -- Não --> C
    F -- Sim --> K{De quem é o turno?}
    K -- Jogador --> L[Exibir estado e menu]
    L --> M{Ação escolhida}
    M -- Usar item --> N[Selecionar e aplicar item]
    N --> L
    M -- Atirar --> O[Aplicar disparo]
    K -- Adversário --> P[OponenteIA escolhe ação]
    P --> Q{Usar item ou atirar?}
    Q -- Usar item --> R[Selecionar e aplicar item]
    R --> F
    Q -- Atirar --> O
    O --> S[Atualizar vidas, cartuchos e turno]
    S --> T{Algum participante chegou a zero?}
    T -- Sim --> H
    T -- Não --> F
```

## 8. Persistência das estatísticas

A classe **PersistenciaJogo** é responsável por salvar e carregar os dados mantidos pela classe estática **Estatisticas**.

Esses dados são armazenados em um arquivo JSON, permitindo que as informações sejam mantidas entre diferentes partidas.

Ao final do jogo, as estatísticas são atualizadas, salvas e apresentadas ao jogador.

## 9. Diagrama de classes

O diagrama abaixo apresenta as principais classes do projeto e suas relações.

```mermaid
classDiagram
    Program --> Jogo : inicia
    Jogo --> EstadoJogo : consulta e atualiza
    Jogo --> InterfaceConsole : exibe e recebe entradas
    Jogo --> RegrasJogo : aplica regras
    Jogo --> OponenteIA : controla decisões
    Jogo --> PersistenciaJogo : utiliza
    RegrasJogo --> EstadoJogo : altera estado
    RegrasJogo --> Item : utiliza
    RegrasJogo --> Estatisticas : atualiza
    OponenteIA --> EstadoJogo : consulta estado
    OponenteIA --> RegrasJogo : aplica ações
    InterfaceConsole --> AcaoJogo : apresenta
    InterfaceConsole --> Item : apresenta
    EstadoJogo --> Item : mantém listas
    PersistenciaJogo --> Estatisticas : salva e carrega
```

O diagrama mostra como as principais classes se relacionam durante a execução. Ele apresenta uma visão simplificada da organização do código.

## 10. Declaração de uso de Inteligência Artificial

Nenhuma inteligência artificial foi utilizada durante a produção deste documento ou em nenhuma outra parte da M3.
