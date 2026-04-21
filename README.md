# Projeto de Visualização Analítica e Cálculo Estruturado: Regressão Linear Simples

## 1. Visão Geral do Projeto
Este repositório contém a implementação acadêmica e prática de uma abstração matemática baseada no Método dos Mínimos Quadrados. O escopo primário reside em modelar a equação fundamental da regressão linear simples através de interfaces estritamente client-side, demonstrando o processamento computacional no navegador utilizando WebAssembly (.NET 10).

### 1.1 Demonstração Visual da Interface

A aplicação possui uma interface interativa responsável por demonstrar visualmente o comportamento da regressão linear simples em tempo real. O utilizador pode movimentar os pontos no plano cartesiano e observar instantaneamente a atualização dos coeficientes matemáticos calculados pelo método dos mínimos quadrados.

A visualização é composta por dois blocos principais:

- Área gráfica SVG com pontos arrastáveis
- Painel lateral de resultados matemáticos
- Atualização em tempo real da reta estimada
- Exibição dinâmica dos coeficientes Alpha e Beta
- Cálculo do R² (nível de determinação)
- Renderização da equação estimada com feedback imediato

![Exemplo da Interface Interativa](./analise/exemplo-1.png)

*Figura:* Exemplo da tela principal da aplicação demonstrando o gráfico com pontos interativos, reta de regressão ajustada dinamicamente e painel lateral com os coeficientes calculados.

#### Elementos demonstrados na interface

- Coeficiente Angular (β)
- Coeficiente Linear (α)
- Equação estimada da reta
- Percentual de aderência estatística (R²)
- Atualização visual da linha de tendência
- Reatividade em tempo real utilizando Blazor WebAssembly

A tela apresentada reforça o objetivo principal do projeto: transformar conceitos estatísticos abstratos em uma experiência visual e didática de alta interatividade, preservando rigor matemático e transparência computacional.

## 2. Embasamento Teórico
A regressão linear é uma abordagem estatística focada em modelar a relação entre uma variável escalar dependente (y) e uma variável explanatória independente (x). A estimativa dos coeficientes populacionais baseia-se na minimização da soma dos quadrados dos resíduos (as diferenças entre o valor linear previsto e a observação real no conjunto de dados).

A equação estrutural é dada por:
y = Bx + A

Onde:
* B (Coeficiente Angular / Inclinação): Determina a variação de y decorrente do aumento unitário de x, regido pela covariância da amostra dividida pela variância de x.
* A (Coeficiente Linear / Intercepto): Refere-se à magnitude da variável quando o eixo x converge para zero.

## 3. Disposição Arquitetural
O repositório é concebido sob um paradigma estrito e simétrico, composto pelos seguintes pilares de sustentação técnica:
* **/analise**: Diretório mandatório de escopo arquitetural, centralizando a especificação de software elaborada (Diagramas da Unified Modeling Language e Diagramas C4 Model). Produzidos formalmente sob padrão PlantUML.
* **/desenvolvimento**: Segmento de código-fonte que implementa a inteligência e as interfaces. O código se subdivide em componentes puramente lógicos de processamento abstrato e componentes de fronteira vinculados ao framework Blazor WebAssembly.

## 4. Tecnologias Empregadas
* Plataforma Computacional: .NET 10.
* Modelo de Componentes: Blazor WebAssembly (Standalone).
* Testes Automatizados: Framework xUnit integrado aos princípios de testes orientados a dados (Data-Driven Tests).
* Metalinguagem de Interface Gráfica: HTML Nativo com SVG interativos gerenciados ativamente por lógicas reativas C#.

## 5. Diretrizes de Lógica
Toda orquestração do programa dispensa linguagens secundárias não determinativas, garantindo o monopólio algorítmico do C# a despeito das camadas de visualização do navegador. A única ponte não nativa decorre da virtualização de tipografia matemática de alta legibilidade, suportada dinamicamente.

## 6. Análise Estrutural e Comportamental (Galeria de Arquitetura)
Em estrita conformidade com as especificações exigidas de governança de repositório, apresentamos a seguir a visão descritiva para a integralidade dos **17 diagramas fundamentais** (13 provenientes da macro-notação UML e 4 da estrutura restrita do C4 Models). Estas plantas estruturais evidenciam a pureza e escalabilidade da Prova de Conceito interativa da Regressão Linear.

### 6.1 Abstração do C4 Models
O modelo C4 fragmenta a engenharia da aplicação em subcamadas de responsabilidade arquitetural crescente:

* **Contexto de Software (`c4_contexto.png`)**
  ![Contexto do Sistema](./analise/c4_contexto.png)
  *Resumo:* Documenta a interação principal entre os usuários não-autenticados, majoritariamente tech leads ou estudantes de estatística, avaliando o ecossistema educacional fechado.

* **Diagrama de Container Architect (`c4_container.png`)**
  ![Container](./analise/c4_container.png)
  *Resumo:* Expõe a totalidade do ambiente como um aplicativo de contêiner singular residente puramente no *lado cliente* via Blazor WebAssembly Framework, descartando a necessidade de clusters ou apis externas após a carga estática.

* **Diagrama de Componente (`c4_componente.png`)**
  ![Componente](./analise/c4_componente.png)
  *Resumo:* Subdivide o binário do contêiner WASM. A inteligência de processamento algébrico (o core isolado C# de Covariância/Variância estatística) é separada rigorosamente da renderização reativa baseada no markup SVG interpretado.

* **Diagrama de Código / Classes Nucleares (`c4_codigo.png`)**
  ![Código e Camadas](./analise/c4_codigo.png)
  *Resumo:* A classe de Motor base operando entidades passivas (`Ponto`), provando a facilidade em derivar todo os testes automatizados da Engine estatística da aplicação independente de qualquer biblioteca visual engasgada no DOM.

### 6.2 Estruturamento Avançado via UML (Unified Modeling Language)

* **Casos de Uso (`casosDeUso.png`)**
  ![Casos de Uso (Use Case)](./analise/casosDeUso.png)
  *Escopo:* Delimita os fluxos do utilizador. Evidencia sua finalidade em arrastar coordenadas cartesianas observando reflexões estritas de tipografia estática matemática reescrevendo em tempo real o Alpha e Beta.

* **Diagrama de Classes (`classes.png`)**
  ![Classes Estruturais](./analise/classes.png)
  *Escopo:* Mostra os padrões de projeto injetados globalmente com baixo acoplamento; `MotorRegressao` independe do UI, facilitando seu transporte futuro a projetos Backend (.NET API).

* **Diagrama de Objetos (`objetos.png`)**
  ![Snapshot de Memória](./analise/objetos.png)
  *Escopo:* Fotografa instâncias alocadas na representação RAM durante cálculos quádruplos pelo motor, no fluxo efêmero em O(N).

* **Componentes (`componentes.png`)**
  ![Componentes Lógicos](./analise/componentes.png)
  *Escopo:* Reforça conexões de submontagens. O dashboard é uma View "burra" (dumb component) roteando eventos nativos para o cálculo interno, e repassando deltas de visualização para a injeção JS na lateral.

* **Implantação / Deployment (`implantacao.png`)**
  ![Nós de Implantação](./analise/implantacao.png)
  *Escopo:* Descreve como as `DLLs` são trafegadas e executadas por meio do ambiente virtual instanciado pelo dotnet mono no v8 javascript Engine.

* **Pacotes Estruturais (`pacotes.png`)**
  ![Pacotes (Packages)](./analise/pacotes.png)
  *Escopo:* Demarca a visão em NameSpaces (`.Web.Core`, `.Web.Componentes`, `.Testes`).

* **Máquina de Estado (`estado.png`)**
  ![Estado (State Machine)](./analise/estado.png)
  *Escopo:* Documenta fisicamente a captura minuciosa do *ptr lock* ou o controle rigoroso da interface com três vertentes de Pointer Event: Descanso, Arraste Ativo e Release de ponteiro para evitar saltos estatísticos fantasmas.

* **Diagrama de Atividades (`atividades.png`)**
  ![Atividades](./analise/atividades.png)
  *Escopo:* Um macro flow processual, partindo da mudança espacial do círculo na interface SVG até a validação rigorosa de premissas (interceptando Variância Y ou X Nula) até o envio seguro da String Latex/KaTeX para visualização.

* **Sequência Temporal de Processos (`sequencia.png`)**
  ![Sequência de Linha de Tempo](./analise/sequencia.png)
  *Escopo:* Fluxograma ordenado mapeável de uma interação de Drag resultando instantaneamente na alteração da variável matemática e seu disparo via StateHasChanged interno do MVC .NET WASM Core.

* **Comunicação Espacial (`comunicacao.png`)**
  ![Comunicação Topológica](./analise/comunicacao.png)
  *Escopo:* Mapeamento de proximidade que descomplexifica o sistema global.

* **Efeito no Tempo e Processamento CPU (`tempo.png`)**
  ![Diagrama de Tempo](./analise/tempo.png)
  *Escopo:* Ilustra a instantaneidade entre o estado "Arrastando" exigindo a chamada imperativa de C# contra o repouso reativo pronto, validando os objetivos *non-functional* do design inicial de latência nula.

* **Interação Contida (`interacao.png`)**
  ![Interação Abrangente](./analise/interacao.png)
  *Escopo:* O overview semântico restritivo, encapsulando dependências em visões parciais para clareza em discussões top-down com engenheiros.

* **Estrutura Composta Final (`estruturaComposta.png`)**
  ![Composta de Arquitetura](./analise/estruturaComposta.png)
  *Escopo:* Expõe portas de acesso a eventos em primitivas HTML do Dashboard que se traduzem em injeções na VirtualDOM pelo *R-Tree diffing process* primário interno do core blazor render-tree build process.
