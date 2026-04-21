---
description: Geração de Diagramas PlantUML via API
---

# Workflow: Geração de Diagramas PlantUML via API

## Objetivo

Converter automaticamente arquivos `.puml` em imagens `.png`, utilizando a API do Kroki, salvando os resultados na mesma pasta de origem.

---

## Entrada

* Diretório: analise/
* Tipo de arquivo: .puml (diagramas PlantUML)

---

## Saída

* Arquivos .png gerados com o mesmo nome dos arquivos .puml
* Local de saída: analise/

---

## Etapas do Workflow

1. Identificar arquivos
   Percorrer todos os arquivos com extensão .puml dentro do diretório analise/

---

2. Log de execução
   Para cada arquivo encontrado, registrar no output:
   Gerando imagem para <arquivo>

---

3. Processar nome do arquivo
   Extrair o nome base do arquivo, removendo:

* Caminho (analise/)
* Extensão (.puml)

Exemplo:
Entrada: analise/diagrama.puml
Saída: diagrama

---

4. Enviar para API
   Para cada arquivo:

URL:
[https://kroki.io/plantuml/png](https://kroki.io/plantuml/png)

Método:
POST

Header:
Content-Type: text/plain

Body:
Conteúdo bruto do arquivo .puml

---

5. Salvar resultado
   Salvar a resposta como:
   analise/<nome_base>.png

---

6. Repetir processo
   Executar para todos os arquivos .puml

---

7. Finalização
   Exibir:
   Finalizado.

---

## Script de Referência

for file in analise/*.puml; do
echo "Gerando imagem para $file..."
base=$(basename "$file" .puml)
curl -s -X POST [https://kroki.io/plantuml/png](https://kroki.io/plantuml/png) -H "Content-Type: text/plain" --data-binary "@$file" -o "analise/$base.png"
done
echo "Finalizado."

---

## Regras e Considerações

* Requer curl instalado
* Necessário acesso à internet
* Arquivos .puml devem estar válidos
* Em caso de erro na API, o .png pode não ser gerado

---

## Possíveis Extensões

* Suporte a SVG ou PDF
* Paralelização
* Integração com CI/CD
* Logs e tratamento de erro mais robustos