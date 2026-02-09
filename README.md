# Desafio - API de Gerenciamento de Pedidos

API RESTful desenvolvida em .NET 8 para gerenciamento de pedidos com cálculo automático de impostos.

## 🚀 Tecnologias

- .NET 8
- C# 12.0
- Entity Framework Core (InMemory Database)
- AutoMapper
- Swagger/OpenAPI
- xUnit (Testes)

## 📋 Funcionalidades

- ✅ Criar pedidos com cálculo automático de impostos
- ✅ Listar todos os pedidos
- ✅ Filtrar pedidos por status
- ✅ Consultar pedido por ID
- ✅ Remover pedidos
- ✅ Suporte a diferentes tipos de cálculo de imposto (Vigente/Simplificado)

## 🏗️ Arquitetura

O projeto segue uma arquitetura em camadas:

- **Desafio.Api**: Camada de apresentação (Controllers)
- **Desafio.Domain**: Regras de negócio e interfaces
- **Desafio.Infra.Data**: Acesso a dados e persistência
- **Desafio.Infra.CrossCutting**: Serviços compartilhados
- **Desafio.Test**: Testes unitários

## ⚙️ Configuração

### Pré-requisitos

- .NET 8 SDK
- Visual Studio 2022 ou VS Code
