# 🎮 Exemplo de Uso - Arcade Games

## Como Jogar

### 1. Executar o Projeto
```bash
dotnet run
```

### 2. Menu Principal
O sistema exibirá o menu com as opções:
- **1** - Jokenpo
- **2** - Forca  
- **3** - Par ou Ímpar
- **0** - Sair

### 3. Exemplos de Jogadas

#### Jokenpo
```
Escolha um jogo (0-3): 1

🎮 JOGANDO JOKENPO 🎮

=== REGRAS DO JOKENPO ===
• Pedra vence Tesoura
• Tesoura vence Papel
• Papel vence Pedra
• Escolha: 1-Pedra, 2-Papel, 3-Tesoura
========================

Digite seu nome: João
Escolha (1-Pedra, 2-Papel, 3-Tesoura): 1

🎯 RESULTADO:
Você escolheu: Pedra
Computador escolheu: Tesoura
Resultado: Você Venceu!
Pontuação: 10 pontos
Data: 15/12/2024 14:30:25
```

#### Forca
```
Escolha um jogo (0-3): 2

🎮 JOGANDO FORCA 🎮

=== REGRAS DA FORCA ===
• Você tem 6 tentativas para adivinhar a palavra
• Digite uma letra por vez
• Palavras são sempre em maiúsculo
• Não há acentos ou caracteres especiais
========================

Digite seu nome: Maria
Palavra: _ _ _ _ _ _ _ _ _ _ _
Tentativas restantes: 6

Digite uma letra: A
Boa! A letra 'A' está na palavra!

Palavra: _ _ _ _ _ A _ _ _ _ A
Letras usadas: A
Tentativas restantes: 6

Digite uma letra: P
Boa! A letra 'P' está na palavra!

Palavra: P _ _ _ _ A _ _ _ _ A
Letras usadas: A, P
Tentativas restantes: 6

...

🎯 RESULTADO:
🎉 PARABÉNS! Você adivinhou a palavra!
Palavra: PROGRAMACAO
Pontuação: 85 pontos
Tentativas usadas: 3
Data: 15/12/2024 14:35:10
```

#### Par ou Ímpar
```
Escolha um jogo (0-3): 3

🎮 JOGANDO PAR OU ÍMPAR 🎮

=== REGRAS DO PAR OU ÍMPAR ===
• Você escolhe par ou ímpar
• Você escolhe um número de 0 a 10
• O computador escolhe um número de 0 a 10
• Se a soma for par e você escolheu par, você vence
• Se a soma for ímpar e você escolheu ímpar, você vence
================================

Digite seu nome: Pedro
Escolha (par/ímpar): par
Digite um número (0-10): 7

🎯 RESULTADO:
Você escolheu: par
Seu número: 7
Número do computador: 3
Soma: 10
A soma é: PAR
Resultado: Você Venceu!
Pontuação: 10 pontos
Data: 15/12/2024 14:40:15
```

### 4. Histórico de Jogos
Após cada jogo, o sistema pergunta se você quer ver o histórico:

```
Deseja ver o histórico de jogos? (s/n): s

📊 HISTÓRICO DE JOGOS 📊
==================================================
Jogador: João
Data: 15/12/2024 14:30:25
Pontuação: 10 pontos
Resultado: VITÓRIA
Jogo: Jokenpo - Pedra vs Tesoura
--------------------------------------------------
Jogador: Maria
Data: 15/12/2024 14:35:10
Pontuação: 85 pontos
Resultado: VITÓRIA
Jogo: Forca - Palavra: PROGRAMACAO
--------------------------------------------------
Jogador: Pedro
Data: 15/12/2024 14:40:15
Pontuação: 10 pontos
Resultado: VITÓRIA
Jogo: Par ou Ímpar - par (10)
--------------------------------------------------

📈 ESTATÍSTICAS:
Total de jogos: 3
Vitórias: 3
Derrotas: 0
Pontuação total: 105
Pontuação média: 35.0
```

### 5. Continuar Jogando
O sistema pergunta se você quer jogar novamente:

```
Deseja jogar novamente? (s/n): s
```

### 6. Sair do Jogo
Para sair, escolha **0** no menu principal ou **n** quando perguntado se quer jogar novamente.

## 🎯 Dicas para Jogar

### Jokenpo
- A pedra é representada pelo número **1**
- O papel é representado pelo número **2**  
- A tesoura é representada pelo número **3**

### Forca
- As palavras são relacionadas à programação
- Não há acentos ou caracteres especiais
- Você pode usar a mesma letra várias vezes (será ignorada)

### Par ou Ímpar
- Você pode escolher "par" ou "ímpar" (com ou sem acento)
- Os números vão de 0 a 10
- A soma determina se é par ou ímpar

## 🏆 Sistema de Pontuação

- **Jokenpo**: 10 pontos por vitória, 5 por empate, 0 por derrota
- **Forca**: 100 pontos - (número de tentativas × 5)
- **Par ou Ímpar**: 10 pontos por vitória, 0 por derrota

---

**Divirta-se! 🎮**
