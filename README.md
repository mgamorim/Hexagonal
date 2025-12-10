# Arquitetura Hexagonal

Solução em .NET 8 implementando arquitetura hexagonal com dois microserviços:


- **PropostaService**
  - CRUD básico de propostas de seguro
  - Endpoints:
    - `POST /api/proposals` – cria proposta
    - `GET /api/proposals` – lista propostas
    - `GET /api/proposals/{id}` – consulta por id
    - `PUT /api/proposals/{id}/status` – altera status (`EmAnalise`, `Aprovada`, `Rejeitada`)

- **ContratacaoService**
  - Realiza contratação de propostas **apenas se estiverem Aprovadas**
  - Endpoints:
    - `POST /api/contracts` – cria contrato a partir de uma proposta aprovada
  - Consulta o **PropostaService** via HTTP (porta de saída – `IProposalStatusProvider`)

---

## Arquitetura

organização:

- `Domain` – entidades e regras de negócio (`Proposal`, `Contract`, `ProposalStatus` etc.)
- `Application` – casos de uso / services e DTOs
- `Infrastructure` – persistência (EF Core) e integrações externas (HTTP)
- `Api` – endpoints minimal APIs (camada de entrada)

Comunicação entre serviços:
- `ContratacaoService` para `PropostaService` via `HttpClient` (adapter externo).


## Tecnologias

- .NET 8
- ASP.NET Core Minimal APIs
- Entity Framework Core (SqlServer)
- Swagger 
- xUnit + Moq (testes do ContratacaoService)

---

## Como rodar

1. Criar bancos no SQL Server usando os scripts em `sql/`:
   - `proposta.sql` → banco de propostas
   - `contratacao.sql` → banco de contratos

2. Ajustar as connection strings nos arquivos:

   - `src/PropostaService/appsettings.json`
   - `src/ContratacaoService/appsettings.json`

3. Ajustar a URL do PropostaService em:

   ```json
   "PropostaService": {
     "BaseUrl": "https://localhost:5001"
   }