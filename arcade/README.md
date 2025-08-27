# 🎮 Arcade Games - Projeto .NET 8 Windows Forms

Um projeto de arcade com 3 jogos clássicos implementado em C# usando .NET 8 Windows Forms, seguindo padrões de design como Factory Method e DTOs.

## 🎯 Jogos Disponíveis

### 1. Jokenpo (Pedra, Papel, Tesoura)
- **Descrição**: Jogo clássico de pedra, papel ou tesoura contra o computador
- **Interface**: Botões para escolher Pedra, Papel ou Tesoura
- **Regras**: 
  - Pedra vence Tesoura
  - Tesoura vence Papel  
  - Papel vence Pedra
- **Pontuação**: 10 pontos por vitória, 5 por empate, 0 por derrota

### 2. Forca
- **Descrição**: Adivinhe a palavra secreta antes que o boneco seja enforcado
- **Interface**: Campo de texto para digitar letras + botão para adivinhar
- **Regras**:
  - 6 tentativas para adivinhar a palavra
  - Digite uma letra por vez
  - Palavras relacionadas à programação
- **Pontuação**: 100 pontos - (número de tentativas × 5)

### 3. Par ou Ímpar
- **Descrição**: Adivinhe se a soma dos números será par ou ímpar
- **Interface**: Botões para escolher Par/Ímpar + seletor numérico
- **Regras**:
  - Escolha par ou ímpar
  - Escolha um número de 0 a 10
  - Computador escolhe um número de 0 a 10
  - Se a soma for do tipo que você escolheu, você vence
- **Pontuação**: 10 pontos por vitória, 0 por derrota

## 🖥️ Interface Gráfica

### Tela Principal
- **Menu de seleção**: Botões grandes e coloridos para cada jogo
- **Histórico**: Botão para visualizar estatísticas completas
- **Design moderno**: Tema escuro com cores vibrantes
- **Responsivo**: Interface adaptável e intuitiva

### Telas dos Jogos
- **Campo de nome**: Digite seu nome antes de jogar
- **Interface específica**: Cada jogo tem sua própria interface otimizada
- **Feedback visual**: Resultados exibidos em tempo real
- **Botões de ação**: Controles intuitivos para cada jogo

### Histórico de Jogos
- **Tabela detalhada**: DataGridView com todas as informações
- **Estatísticas**: Resumo completo de vitórias, derrotas e pontuações
- **Filtros**: Visualização organizada por tipo de jogo
- **Exportação**: Dados estruturados para análise

## 🏗️ Arquitetura e Padrões de Design

### Factory Method Pattern
- **GameFactory**: Responsável por criar instâncias dos jogos
- **IGame**: Interface comum para todos os jogos
- **Implementações**: JokenpoGame, ForcaGame, ParOuImparGame

### DTOs (Data Transfer Objects)
- **GameDTO**: Classe base abstrata para todos os jogos
- **JokenpoDTO**: Dados específicos do Jokenpo
- **ForcaDTO**: Dados específicos da Forca
- **ParOuImparDTO**: Dados específicos do Par ou Ímpar

### Windows Forms Architecture
- **MainForm**: Tela principal com menu de jogos
- **GameForm**: Formulário genérico para execução dos jogos
- **HistoryForm**: Visualização do histórico e estatísticas
- **Separation of Concerns**: Lógica de negócio separada da interface

### Estrutura do Projeto
```
teste.sor/
├── Models/
│   ├── DTOs/
│   │   └── GameDTO.cs
│   └── Enums/
│       └── GameType.cs
├── Interfaces/
│   └── IGame.cs
├── Games/
│   ├── JokenpoGame.cs
│   ├── ForcaGame.cs
│   └── ParOuImparGame.cs
├── Factories/
│   └── GameFactory.cs
├── Services/
│   └── GameHistoryService.cs
├── Forms/
│   ├── MainForm.cs
│   ├── MainForm.Designer.cs
│   ├── GameForm.cs
│   ├── GameForm.Designer.cs
│   ├── HistoryForm.cs
│   └── HistoryForm.Designer.cs
└── Program.cs
```

## 🚀 Como Executar

### Pré-requisitos
- **.NET 8 SDK** instalado
- **Windows 10/11** (para Windows Forms)
- **Visual Studio 2022** ou **VS Code**

### Execução
```bash
cd teste.sor
dotnet run
```

### Compilação
```bash
dotnet build
```

## 🎮 Funcionalidades da Interface

### ✅ Interface Gráfica Completa
- **Menu principal** com botões para cada jogo
- **Formulários específicos** para cada jogo
- **Histórico visual** com tabela de dados
- **Design responsivo** e moderno

### ✅ Sistema de Pontuação
- **Pontuação automática** baseada no desempenho
- **Histórico persistente** durante a sessão
- **Estatísticas detalhadas** por jogador

### ✅ Experiência do Usuário
- **Interface intuitiva** com botões e cliques
- **Feedback visual** imediato
- **Validação de entrada** automática
- **Mensagens informativas** claras

### ✅ Tratamento de Erros
- **Validação robusta** de entradas
- **Mensagens de erro** amigáveis
- **Recuperação automática** de estados inválidos

## 📊 Sistema de Histórico

O `GameHistoryService` mantém:
- **Lista completa** de todos os jogos jogados
- **Estatísticas por jogador** com filtros
- **Vitórias e derrotas** com detalhes
- **Pontuação total e média** calculadas automaticamente
- **Visualização em tabela** organizada e clara

## 🔧 Tecnologias Utilizadas

- **.NET 8**: Framework principal
- **Windows Forms**: Interface gráfica
- **C#**: Linguagem de programação
- **Design Patterns**: Factory Method, DTOs
- **SOLID Principles**: Seguidos na implementação
- **Event-Driven Programming**: Para interações da interface

## 🎯 Melhorias Implementadas

- ✅ **Interface gráfica completa** com Windows Forms
- ✅ **Botões e cliques** ao invés de digitação
- ✅ **Design moderno** com tema escuro
- ✅ **Histórico visual** com DataGridView
- ✅ **Feedback visual** em tempo real
- ✅ **Validação automática** de entradas
- ✅ **Jogo Snake adicionado** com simulação visual
- ✅ **Correção do Jokenpo** - resultados salvos corretamente
- ✅ **Correção da Forca** - palavra mostrada no final
- ✅ **Sistema de pontuação melhorado** para todos os jogos

## 🎯 Melhorias Futuras

- [ ] Persistência de dados (banco de dados)
- [ ] Sons e efeitos visuais
- [ ] Multiplayer local
- [ ] Mais jogos
- [ ] Sistema de ranking online
- [ ] Configurações personalizáveis
- [ ] Temas visuais alternativos

## 👨‍💻 Desenvolvido com

- **Padrão Factory Method**: Para criação de jogos
- **DTOs**: Para transferência de dados
- **Windows Forms**: Para interface gráfica
- **Services**: Para lógica de negócio
- **Enums**: Para tipos de jogos
- **Event-Driven Architecture**: Para interações

## 🖱️ Como Usar a Interface

1. **Execute o programa**: `dotnet run`
2. **Digite seu nome**: No campo de texto
3. **Clique no jogo**: Escolha entre Jokenpo, Forca ou Par ou Ímpar
4. **Jogue**: Use os botões e controles da interface
5. **Veja o resultado**: Feedback visual imediato
6. **Consulte o histórico**: Clique em "Ver Histórico"
7. **Jogue novamente**: Volte ao menu principal

---

**Divirta-se jogando com a nova interface gráfica! 🎮🖱️**
