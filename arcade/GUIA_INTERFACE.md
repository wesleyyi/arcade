# 🖱️ Guia de Uso - Interface Gráfica

## 🚀 Iniciando a Aplicação

### 1. Executar o Programa
```bash
cd teste.sor
dotnet run
```

### 2. Tela Principal
A aplicação abrirá com a tela principal mostrando:
- **Título**: "🎮 BEM-VINDO AO ARCADE GAMES! 🎮"
- **Botões dos jogos**: 3 botões grandes e coloridos
- **Botão de histórico**: Para ver estatísticas
- **Botão de sair**: Para fechar a aplicação

## 🎮 Como Jogar

### Passo 1: Escolher um Jogo
Clique em um dos botões:
- **🪨 JOKENPO** - Pedra, Papel ou Tesoura
- **💀 FORCA** - Adivinhe a palavra secreta
- **🔢 PAR OU ÍMPAR** - Adivinhe se a soma será par ou ímpar

### Passo 2: Inserir Nome
- Digite seu nome no campo de texto
- Clique em **"🎯 INICIAR JOGO"**
- O campo ficará desabilitado após iniciar

### Passo 3: Jogar
Cada jogo tem sua interface específica:

#### 🪨 Jokenpo
- **3 botões**: Pedra, Papel, Tesoura
- **Clique** no botão da sua escolha
- **Resultado** aparece imediatamente
- **Pontuação**: 10 pontos por vitória, 5 por empate

#### 💀 Forca
- **Campo de texto**: Digite uma letra
- **Botão "🔍 ADIVINHAR"**: Clique após digitar
- **Palavra oculta**: Aparece com espaços para letras
- **Tentativas**: Contador de tentativas restantes
- **Letras usadas**: Lista das letras já tentadas

#### 🔢 Par ou Ímpar
- **2 botões**: Par ou Ímpar
- **Seletor numérico**: Escolha um número de 0 a 10
- **Botão "🎯 JOGAR"**: Inicia a rodada
- **Resultado**: Mostra números e soma

## 📊 Histórico de Jogos

### Acessar Histórico
- Clique em **"📊 VER HISTÓRICO"** na tela principal
- Uma nova janela abrirá com a tabela de dados

### Informações Disponíveis
- **Jogador**: Nome do jogador
- **Data/Hora**: Quando o jogo foi jogado
- **Pontuação**: Pontos obtidos
- **Resultado**: Vitória ou Derrota
- **Tipo de Jogo**: Jokenpo, Forca ou Par ou Ímpar
- **Detalhes**: Informações específicas do jogo

### Estatísticas
Na parte inferior da tela de histórico:
- **Total de jogos**: Quantidade total
- **Vitórias**: Número de vitórias
- **Derrotas**: Número de derrotas
- **Pontuação total**: Soma de todos os pontos
- **Pontuação média**: Média de pontos por jogo

## 🎨 Características da Interface

### Design
- **Tema escuro**: Fundo escuro com texto claro
- **Cores vibrantes**: Botões coloridos para cada ação
- **Emojis**: Ícones visuais para melhor identificação
- **Fontes modernas**: Segoe UI para melhor legibilidade

### Responsividade
- **Janelas redimensionáveis**: Adaptam-se ao conteúdo
- **Controles organizados**: Layout limpo e intuitivo
- **Feedback visual**: Mudanças de cor nos botões
- **Tooltips**: Dicas ao passar o mouse

### Validação
- **Nome obrigatório**: Deve digitar o nome antes de jogar
- **Letras únicas**: Na forca, não pode repetir letras
- **Números válidos**: No par ou ímpar, apenas 0-10
- **Mensagens de erro**: Avisos claros quando algo está errado

## 🔧 Controles da Interface

### Botões Principais
- **Verde**: Ações positivas (iniciar, jogar, adivinhar)
- **Azul**: Informações (histórico)
- **Vermelho**: Sair/fechar
- **Cinza**: Voltar/cancelar

### Campos de Texto
- **Nome**: Campo obrigatório para identificação
- **Letra**: Campo único para adivinhar na forca
- **Número**: Seletor numérico para par ou ímpar

### Tabela de Histórico
- **Cabeçalhos**: Clique para ordenar
- **Linhas**: Clique para selecionar
- **Rolagem**: Use a barra de rolagem para ver mais dados

## 🎯 Dicas de Uso

### Para Melhor Experiência
1. **Digite seu nome** antes de começar qualquer jogo
2. **Leia as instruções** que aparecem em cada jogo
3. **Use o histórico** para acompanhar seu progresso
4. **Experimente todos os jogos** para variedade
5. **Observe as cores** dos botões para orientação

### Navegação
- **Voltar**: Use o botão "⬅️ VOLTAR" para retornar ao menu
- **Fechar**: Use "❌ FECHAR" ou o X da janela
- **Histórico**: Acesse a qualquer momento pela tela principal

### Problemas Comuns
- **Campo vazio**: Digite seu nome antes de iniciar
- **Letra repetida**: Escolha uma letra diferente na forca
- **Número inválido**: Use apenas números de 0 a 10
- **Janela não abre**: Verifique se o .NET 8 está instalado

## 🏆 Sistema de Pontuação

### Jokenpo
- **Vitória**: 10 pontos
- **Empate**: 5 pontos
- **Derrota**: 0 pontos

### Forca
- **Vitória**: 100 - (tentativas × 5)
- **Derrota**: 0 pontos

### Par ou Ímpar
- **Vitória**: 10 pontos
- **Derrota**: 0 pontos

---

**Aproveite a interface gráfica intuitiva e divirta-se! 🎮🖱️**
