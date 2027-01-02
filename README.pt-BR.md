# Feature Flags Platform

[English](README.md) | **Português**

Uma plataforma multi-tenant de feature flags, com foco em arquitetura SaaS, baixa latência e entrega contínua.

> **Status:** fundação em andamento. `docker compose up --build --wait` inicia o PostgreSQL e uma API que apenas responde em http://localhost:4331/health/live, ainda sem funcionalidades; este README descreve o desenho pretendido.

## Problema

Times querem liberar funcionalidades aos poucos e desligá-las em segundos, sem um novo deploy. As aplicações que dependem da plataforma também precisam continuar funcionando quando a própria plataforma estiver fora do ar.

## Desafios de engenharia

- **Resiliência:** as aplicações clientes mantêm as últimas flags conhecidas se a plataforma ficar indisponível
- **Latência:** consultar uma flag não pode deixar lenta a aplicação que a usa
- **Rollout consistente:** o mesmo usuário sempre recebe o mesmo resultado em uma liberação por porcentagem
- **Isolamento:** nenhum cliente consegue ler ou afetar as flags de outro

## Escopo planejado

- **Front-end:** console de flags e segmentos, com permissões por papel e o histórico de mudanças de cada flag
- **Back-end:** multi-tenancy, regras de rollout gradual, API de avaliação com cache, SDK cliente
- **Infraestrutura:** infraestrutura como código, CI/CD com deploy blue-green e rollback, objetivos de nível de serviço (SLOs)

**Fora do escopo:** cobrança e análise de experimentos (estatística de testes A/B).

## Stack

| Área | Escolha |
|---|---|
| Front-end | React, TypeScript |
| Back-end | C#, .NET |
| SDK cliente | TypeScript |
| Banco de dados | PostgreSQL |
| Infraestrutura | Docker Compose, Ansible testado no CI, demo estática no GitHub Pages |

## Roadmap

- [x] Requisitos, arquitetura e primeiros registros de decisão
- [ ] Fundação
- [ ] Primeiro liga/desliga de ponta a ponta: API, SDK e uma página
- [ ] Regras, segmentos e rollout consistente
- [ ] Resiliência do SDK e um playground público
- [ ] Console de gestão, permissões e histórico de mudanças
- [ ] Aplicações no navegador
- [ ] Deploy blue-green e rollback
- [ ] Objetivos de nível de serviço e primeira versão

## Documentação

Documentos técnicos em inglês.

- [Requisitos](docs/requirements.md)
- [Arquitetura](docs/architecture.md)
- [Registros de decisão](docs/adr/README.md)
- [Direção visual](docs/design.md)
- [Marcos e issues](docs/roadmap-issues.md)
