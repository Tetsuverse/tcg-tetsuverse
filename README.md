# tcg-tetsuverse


Documentação Técnica do Módulo TCG — Projeto Tetsuverse

Este documento serve como a Semente de Contexto de Engenharia para o módulo de Card Game Colecionável (TCG) do ecossistema Tetsuverse. O sistema foi desenvolvido utilizando a filosofia Engine First, empregando código em C# puro e desacoplado de MonoBehaviour para garantir determinismo matemático absoluto, preparando nativamente a arquitetura para suportar o modelo de Netcode Rollback (P2P Síncrono).

🗺️ Visão Geral da Arquitetura Lógica

O jogo rejeita o acoplamento visual rígido da Unity. A engine gerencia estruturas de dados, enquanto a Unity atua estritamente como a camada reativa de Front-end (apresentação visual 3D, partículas e áudio).
TcgCombatManager (Maestro)
├── TurnSystem (TcgTurnSystem)       ➔ Máquina de Estados de 5 fases determinísticas.
├── PlayerField (TcgPlayerField)     ➔ Tabuleiro com 3 Slots de Avatares, Guardiões e Suportes.
├── PlayerHand (TcgHand)             ➔ Gerenciador reativo da mão e travas de limite (Mão máx: 5).
├── PlayerDeck (TcgDeck)             ➔ Pilha de compras com embaralhameto Fisher-Yates e Deck Out.
└── Graveyard (TcgGraveyard)         ➔ Pilha de descarte com limpeza automática em cadeia.

🗂️ Componentes do Sistema (Scripts Criados)


1. Dados e Atributos Flutuantes (TcgCardData.cs)

• Conceito: Define os cards (Avatares, Guardiões, Energias, Terrenos e Auxiliares) contendo Profissões, Bênçãos Elementais e Setas Direcionais (ArrowDirection).
• Design Otimizado: Rejeita alterações físicas permanentes nos atributos. Utiliza propriedades calculadas dinamicamente (CurrentAttack, CurrentDefense, CurrentVelocity) que varrem em tempo real a lista de equipamentos acoplados e modificadores temporários (TemporaryModifier). Se um bônus é destruído, o status do card é recalculado e corrigido instantaneamente.

2. Máquina de Estados Crítica (TcgTurnSystem.cs)

• Conceito: Controla o carrossel cronológico das 5 fases oficiais do jogo:
	1. DrawPhase (Fase de Saque obrigatória).
	2. MainPhase1 (Preparação, baixar energia e invocações).
	3. BattlePhase (Cadeia de ataques por setas).
	4. MainPhase2 (Oportunidades táticas pós-combate).
	5. EndStep (Fim de turno, checagem de efeitos e descartes).
• Regras Implementadas: No Turno Global 1, ataques são estritamente proibidos (o sistema pula a BattlePhase automaticamente).

3. O Tabuleiro Dinâmico (TcgPlayerField.cs)

• Conceito: Gerencia o espaço do duelo composto simetricamente por:
	• 3 Slots de Avatares (Esquerda, Meio, Direita).
	• 3 Slots de Guardiões Vinculados (Vínculo Vital: Se o Avatar morre, o Guardião cai).
	• 3 Sub-Slots de Cartas Auxiliares por Avatar (Para equipamentos ou mágicas contínuas).
	• 1 Slot de Terreno Global (Modificadores ambientais de campo).
• Anti-Engessamento: Os métodos GetMaxEnergyLimit() e GetMaxSummonLimit() consultam as cartas em campo à procura de efeitos específicos (Ex: "ModifyMaxEnergyPerTurn"), permitindo que cards quebrem as regras básicas e aumentem o limite da rodada (de 1 para 3 energias, por exemplo).

4. Gerenciamento e Punição de Recursos (TcgHand.cs & TcgDeck.cs)

• TcgHand: Gerencia as cartas na mão do jogador. No EndStep, se o jogador possuir mais de 5 cartas na mão, o sistema bloqueia a passagem automática de turno até que ele realize descartes voluntários.
• TcgDeck: Pilha que realiza o embaralhameto aleatório via algoritmo de Fisher-Yates no início de cada partida. Se um saque falhar por falta de cartas, o jogador sofre derrota imediata por Deck Out.

5. A Esteira de Combustível (TcgEnergyPool.cs)

• Conceito: Energias são tratadas estritamente como recursos/combustível e não alteram status diretamente. Armazena os valores ativos e gastos baseados nas Bênçãos Elementais. Ao fim de uma rodada inteira (Seu turno + Turno do adversário), todas as energias são restauradas.

6. Validador de Baralhos Inteligente (TcgDeckBuilder.cs - Classe Parcial)

• Validação de Regras: Garante que o deck possua entre 40 e 60 cartas e respeite a lista de restrições do meta (Allowed [máx 3], SemiLimited [máx 2], Limited [máx 1] e Banned [proibido]).
• Ponte entre Repositórios: Através da palavra-chave partial, a classe estende um método que conecta o TCG ao motor White Label (Repo 1), comparando o deck do jogador com o inventário real de sua conta no Gacha, impedindo injeções ilícitas de cartas não obtidas.
• Exceção de Energias: Cartas do tipo CardType.Energy ignoram o limite de cópias, permitindo baralhos com energias ilimitadas para consistência econômica.

7. Arena de Ativação Rápida (TcgActionResolver.cs)

• Conceito: Gerencia a Arena Central. Quando uma carta Auxiliar (Mágica) de uso único é jogada da mão, ela entra nessa área neutra, dispara seus efeitos matemáticos modificadores imediatos e é enviada diretamente ao Cemitério.

8. Carrossel de Ataques e Punição Tática (TcgBattleResolver.cs)

• O Loop de Setas: O ataque progride em cadeia baseado no direcionamento das setas do atacante.
	• Salto de Slots: Se apontar para um aliado morto, o fluxo salta o espaço vago e busca o próximo vivo.
	• Loop Circular: Se o fluxo estourar as bordas (Esquerda no Slot 1 ou Direita no Slot 3), ele dá a volta no tabuleiro como um carrossel e ativa a extremidade oposta.
• Contra-Ataque: O cálculo baseia-se estritamente em ATK vs DEF na Arena Central. Se o ATK for menor que a DEF do defensor, o atacante é destruído e a Fase de Batalha inteira é abortada imediatamente, punindo o erro de cálculo tático do jogador.
• Condição de Vitória (Méritos): O primeiro jogador a alcançar 20 Pontos de Mérito vence. Os pontos são conquistados ao destruir cartas oponentes (ganha pontos iguais ao nível de mérito/raridade do card destruído) ou ao desferir ataques diretos contra o campo vazio.

9. Limpeza em Cadeia (TcgGraveyard.cs)

• Conceito: Controla a pilha de descarte. Ao destruir um slot do campo, ele varre automaticamente em cascata o Avatar, os 3 sub-slots de suportes/equipamentos vinculados e o seu Guardião Elemental (Vínculo Vital), despachando tudo de forma organizada para a pilha de descarte sem deixar dados fantasmas na memória.

🎯 Ponto Parado e Próximos Passos (Para a próxima IA)

O backend lógico básico está completo, testado via console e integrado ao motor White Label através de um GameTestController.cs.
O próximo passo é realizar o Refinamento de Batalha, especificamente ensinando o sistema do TcgBattleResolver.cs a consultar as bênçãos e habilidades passivas dos Guardiões acoplados no momento em que o cálculo matemático de combate estiver rodando na Arena Central.