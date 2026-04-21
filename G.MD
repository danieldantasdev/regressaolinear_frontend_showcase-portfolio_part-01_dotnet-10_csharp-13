# Documento Mestre - Projeto Regressão Linear (Showcase Técnico)

## 1. Resumo do Entendimento
* **O que é:** Um projeto independente dedicado à visualização interativa e ensino da regressão linear simples.
* **Propósito:** Atuar como um Showcase Técnico / Portfólio demonstrando alto nível em .NET 10, arquitetura de software, matemática e renderização Frontend nativa com C#.
* **Público-alvo:** Recrutadores, engenheiros de software, tech leads e entusiastas da estatística.
* **Mecanismos Vitais:** Manipulação drag-and-drop de pontos interativos por cima de um SVG gerado nativamente. Todo processamento ocorre instantaneamente, reagindo a cada pixel alterado, recalculando fórmulas simultaneamente (reta de melhor ajuste, $R^2$, variância, e afins).
* **Escopo Limitado:** Sem cadastros de usuário, sem persistência pesada em banco de dados ou painel administrativo. 

## 2. Requisitos Não-Funcionais e Premissas Assumidas
* **Acessibilidade de Hospedagem:** A aplicação deve rodar como um app Frontend estático (Blazor WebAssembly executando inteiramente no navegador do cliente), reduzindo os custos diretos de hospedagem (suportando perfeitamente GitHub Pages, Vercel ou afins).
* **Performance do Hot-Path:** A Renderização deve custar ínfimos milissegundos devido à alta eficiência computacional no WASM num caso de amostras comumente pequenas (ex $< 100$ pontos de layout para propósitos de demonstração).
* **Qualidade Exigida:** Testes unitários com a abstração (xUnit, DataDriven) validando toda as premissas matemáticas. Variáveis independentes da visualização para aplicar Arquitetura Limpa nos contextos de processamento C#.

## 3. Log de Decisão (Decision Log)
1. **Decisão WebAssembly vs. JS Interop Base**
   * **Decisão:** Opção WebAssembly com SVGs nativos no Blazor para renderizar formas.
   * **Alternativa:** Utilizar Chart.js, D3.js, Highcharts via chamadas assíncronas do `IJSRuntime`.
   * **Motivo da Escolha:** A comunicação bi-direcional WebAssembly -> TypeScript possui latência microscópica, porém sensível em um evento de arraste que aciona "60 frames por segundo" de *callbacks*. Para dominar inteiramente a prova da competência, processar SVG puramente pelo DOM de virtualização nativa que o .NET 10 traz fornece máxima estabilidade técnica em C# livre de dependência.

2. **Decisão Tratamento Matemático (Edge Cases)**
   * **Decisão:** Capturar cenários matematicamente impossíveis sem o estouro de Exception visual ou modal abrupto - mantendo na UI de explicações um quadro sobre estatística nula.
   * **Alternativas:** `Try-Catch` soltando Pop-Up de erro pelo navegador ou Console C#.
   * **Motivo da Escolha:** O objetivo máximo de um portfólio interativo educando com UX impecável é guiar os que testam o sistema. A "quebra intencional" atesta excelência na resiliência do Engenheiro a edge-cases estatísticos na divisão da inclinação (variância = 0).

## 4. O Design Final (Especificações de Arquitetura)
* **.NET Versão:** `.NET 10`.
* **Framework:** Blazor WebAssembly Standalone.
* **Diretórios Base (Contexto Lógico):** 
  * `Core`: Matemática pura (Covariância, Variância, Inclinação e RMSE), estritamente coibido o uso de chamadas Blazor internamente.
  * `UI.Components`: SVGs criativos, MathJax/KaTeX Wrappers e controles arrastáveis do gráfico dinâmico.
  * `Tests`: Suite de simulação cobrindo os pilares do cálculo contendo conjuntos de validação em Mock baseados no R-Core Project.
* **Componentes Exclusivos da Camada de Canvas (Visual):** A classe `InteractivePoint` emitirá as notificações passivas com Observer Pattern para evitar sobrecargas de atualizações completas de telas - focando apenas na recompilação do trecho dependente.
