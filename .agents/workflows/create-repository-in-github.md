---
description: Criar Repositório GitHub seguindo padrão de nomenclatura
---

# Workflow: Criar Repositório GitHub seguindo padrão de nomenclatura

## Objetivo
Criar automaticamente um repositório no GitHub utilizando um padrão de nomenclatura consistente baseado neste exemplo:

evently_webapi_course-milan-jovanovic-modular-monolith_part-12_dotnet-8_csharp-12

## Convenção obrigatória para nome do repositório

Formato:

{project}_{project_type}_{context}_{part}_{tech_stack}_{language_version}

### Regras
- Tudo em minúsculo
- Separar grandes blocos com underscore `_`
- Dentro de blocos compostos, usar hyphen `-`
- Nunca usar espaços
- Nunca usar caracteres especiais
- Sempre incluir:
  - nome do projeto
  - tipo do projeto
  - contexto/curso/autor
  - parte/módulo
  - stack principal
  - linguagem e versão

### Exemplos válidos
- evently_webapi_course-milan-jovanovic-modular-monolith_part-12_dotnet-8_csharp-12
- financeapp_backend_course-clean-architecture_part-03_nodejs-22_typescript-5
- ecommerce_frontend_course-react-advanced_part-07_nextjs-15_typescript-5
- inventory_microservice_course-kafka-ddd_part-02_java-21_springboot-3
- taskmanager_mobile_course-flutter-clean-architecture_part-05_flutter-3_dart-3

## Template de nome

Use sempre este template:

{project}_{type}_{source-or-context}_{part}_{primary-tech}_{language-version}

## Campos esperados
- project
  - Nome principal do projeto
- type
  - webapi
  - backend
  - frontend
  - mobile
  - microservice
  - cli
  - worker
  - library
- source-or-context
  - course-milan-jovanovic-modular-monolith
  - course-clean-architecture
  - tutorial-youtube
  - study-ddd
  - study-event-driven
- part
  - part-01
  - part-02
  - module-01
  - episode-03
- primary-tech
  - dotnet-8
  - nextjs-15
  - nodejs-22
  - springboot-3
  - flutter-3
- language-version
  - csharp-12
  - typescript-5
  - java-21
  - dart-3

## Descrição do repositório

A descrição deve ser detalhada e seguir o padrão:

Projeto desenvolvido como parte de {curso/contexto}, abordando {tema principal}. Implementado com {stack principal} e {linguagem}, incluindo conceitos de {arquitetura}, {patterns}, {integrações} e {boas práticas}.

### Exemplo
Projeto desenvolvido como parte do curso Milan Jovanovic Modular Monolith, abordando arquitetura modular monolith com DDD. Implementado com .NET 8 e C# 12, incluindo conceitos de CQRS, Clean Architecture, MediatR, Entity Framework, autenticação, observabilidade e boas práticas de API.

## Topics / Tags

Sempre gerar entre 8 e 20 topics.

### Exemplo de topics
- dotnet
- dotnet-8
- csharp
- csharp-12
- webapi
- modular-monolith
- ddd
- cqrs
- clean-architecture
- mediatr
- entity-framework
- postgresql
- docker
- authentication
- observability
- course-project

## Workflow de execução

1. Receber os dados do projeto
2. Montar o nome do repositório no padrão obrigatório
3. Montar a descrição detalhada
4. Gerar topics relevantes
5. Criar o repositório no GitHub
6. Retornar:
   - nome final
   - descrição
   - topics
   - url do repositório

## Exemplo de payload

```json
{
  "project": "evently",
  "type": "webapi",
  "context": "course-milan-jovanovic-modular-monolith",
  "part": "part-12",
  "primaryTech": "dotnet-8",
  "languageVersion": "csharp-12",
  "descriptionTheme": "arquitetura modular monolith com DDD",
  "topics": [
    "dotnet",
    "dotnet-8",
    "csharp",
    "csharp-12",
    "webapi",
    "modular-monolith",
    "ddd",
    "cqrs",
    "clean-architecture",
    "mediatr"
  ]
}