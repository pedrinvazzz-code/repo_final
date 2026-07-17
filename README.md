# Programação Orientada a Objetos em C#

Exercícios e projetos desenvolvidos na disciplina de Programação Orientada a Objetos do curso de **Gestão da Informação da Universidade Federal de Uberlândia (UFU)**.

> 💡 **Todos os códigos deste repositório foram escritos manualmente por mim**, como parte do meu aprendizado em C# e POO. A disciplina exige implementação individual e sem uso de ferramentas de IA. Cada solução aqui foi pensada, escrita e depurada linha por linha.

## Sobre

O repositório está organizado por conceito, seguindo a progressão natural da disciplina: começa na sintaxe básica do C# e termina em um sistema completo aplicando herança, polimorfismo e interfaces.

Os enunciados originais são de autoria do professor da disciplina e não estão incluídos aqui. Cada pasta contém uma descrição resumida, com minhas palavras, do que foi implementado.

## Estrutura

| Pasta | Conteúdo |
|-------|----------|
| `01-introducao-e-fundamentos` | Primeiros programas em C#: entrada e saída no console, cálculo de IMC, estruturas condicionais (if-else, operador ternário, switch-case) |
| `02-repeticao-e-arrays` | Estruturas de repetição (for, while, do-while), manipulação de strings caractere a caractere, arrays e menus interativos |
| `03-classes-e-objetos` | Primeiras classes: veículos, vetor geométrico em R³ e conta bancária com operações de depósito e saque |
| `04-encapsulamento` | Modificadores de acesso, atributos privados, métodos get/set, validação de dados e comparação entre objetos |
| `05-propriedades-e-estaticos` | Propriedades (get/set e computadas com `=>`), atributos e métodos estáticos, contagem de instâncias |
| `06-namespaces-e-biblioteca-net` | Painel de pontos luminosos animado no console (SetCursorPosition, ConsoleColor, Thread.Sleep) e verificador de palíndromos usando Stack |
| `07-arquivos-e-excecoes` | Sistema de cadastro de clientes com persistência em JSON (StreamWriter, JsonSerializer) e tratamento de exceções |
| `08-heranca` | Hierarquias de classes: pessoas físicas/jurídicas e contas bancárias com construtores encadeados |
| `09-classes-abstratas-e-sobrescrita` | Métodos virtuais e abstratos, sobrescrita (override), hierarquia de funcionários e sistema de pagamentos (Pix e crédito) |
| `10-polimorfismo-e-interfaces` | Polimorfismo, ligação dinâmica e interfaces, com exemplos de animais e objetos localizáveis por GPS |
| `11-projeto-final-locadora` | **Projeto final:** sistema de locadora de veículos em console, integrando todos os conceitos da disciplina |

## Destaque: Projeto Final 🚗

Sistema completo de gerenciamento de locadora de veículos em memória, com:

- Cadastro de clientes (pessoas físicas e empresas) e três tipos de veículos (automóveis, ônibus e motocicletas)
- Herança e classes abstratas para modelar clientes e veículos
- Interface para cálculo de seguros com regras específicas por tipo
- Repositórios com listas genéricas (`List<T>`) e busca por código
- Geração automática e incremental de códigos usando membros estáticos
- Cálculo do valor total da locação (diárias + seguros do cliente e do veículo)

## Tecnologias

- **C#** / .NET
- Visual Studio Community e VS Code
- Console Applications

## Conceitos aplicados

Encapsulamento • Propriedades • Membros estáticos • Herança • Classes abstratas • Métodos virtuais e sobrescrita • Polimorfismo • Interfaces • Tratamento de exceções • Manipulação de arquivos • Serialização JSON • Coleções (arrays, List, Stack)

---

📫 Encontre meus outros projetos de dados em [github.com/pedrinvazzz-code](https://github.com/pedrinvazzz-code)
