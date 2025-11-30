# Ecommerce Microservices

## Descrição do Projeto

Este projeto implementa uma aplicação de e-commerce utilizando **arquitetura de microserviços**, composta por:

- **InventoryService**: Gestão de estoque de produtos (CRUD, consulta de disponibilidade).
- **OrderService**: Gestão de pedidos de vendas (criação de pedidos, validação de estoque, notificação de vendas).
- **AuthService**: Serviço de autenticação usando JWT.
- **ApiGateway**: Ponto de entrada unificado para todos os microserviços.
- **RabbitMQ**: Comunicação assíncrona entre microserviços (notificação de pedidos).

O sistema foi desenvolvido com **.NET 9**, **Entity Framework**, **RabbitMQ**, **JWT** e **SQL Server**.

---

## Tecnologias Utilizadas

- .NET 9 (C#)
- Entity Framework Core
- SQL Server
- RabbitMQ
- JWT (Json Web Token)
- RESTful API
- Swagger (documentação de API)

---

## Funcionalidades

### InventoryService

- CRUD de produtos (Nome, Preço, Quantidade)
- Consulta de disponibilidade de estoque
- Atualização automática do estoque após pedidos via RabbitMQ

### OrderService

- Criação de pedidos com validação de estoque
- Consulta de pedidos
- Notificação assíncrona ao InventoryService quando um pedido é confirmado

### Comum

- Autenticação via JWT para todos os endpoints
- Documentação de API via Swagger

---

## Pré-requisitos

- .NET 9 SDK
- SQL Server ou outro banco relacional
- RabbitMQ (com interface de gerenciamento opcional)

---
