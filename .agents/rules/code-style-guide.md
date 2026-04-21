---
trigger: always_on
---

# Análise

## Documentação:

- Todo projeto precisa ter um README.md explicando detalhadamente sobre o projeto em questão, sem utilizar emojis, e sendo bem formal e teoórico.
- Todos os diagramas precisam ser em .plantuml ou .puml e devem ficar na pasta 'analise' que ficará sempre na raíz de todo projeto.
- Todo projeto deve ter os 13 diagramas da UML e os 4 do C4 models na pasta de 'analise' no formato .plantuml ou .puml.

# Desenvolvimento

## Linguagem do Código: 

- Todas as declarações de variáveis, nomes de funções, classes, objetos e comentários devem ser escritos obrigatoriamente em Português (Brasil). 
- A documentação técnica e as mensagens de commit também devem seguir este idioma.
- Todo código desenvolvido precisa ficar dentro do diretorio 'desenvolvimento' na raíz do projeto ao nível da pasta 'analise'.

## Padrões de Naming: 

- Utilize o padrão PascalCase para classes e camelCase para variáveis e funções, sempre em português (ex: ProcessarPagamento, listaUsuarios).

## Comentários
- Nunca coloque nenhum comentário, as funções e classes devem ter nomes bem grande e explicativos, a ponto de não precisar colocar comentário.
- Os únicos comentários permitidos é o summary do C#.

# Agente

## Manutenção do Contexto (G.MD): 

- O agente deve manter e atualizar constantemente o arquivo G.MD (ou intent.md) em Português. Este arquivo serve como o guia mestre do projeto (PRD), contendo as regras de negócio, rotas, tecnologias e o estado atual do desenvolvimento.

## Modo de Pensamento (Planning Mode): 

- Para qualquer criação de lógica complexa ou novos módulos, o agente deve priorizar o uso do Planning Mode para garantir que a arquitetura em português seja coerente e livre de erros lógicos.

## Referência de Contexto: 

- Sempre que houver dúvida sobre uma regra de negócio definida anteriormente, o agente deve consultar o arquivo G.MD ou intent.md usando a referência de contexto @ antes de propor alterações.