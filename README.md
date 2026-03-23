# 🏠 Rental Pipeline API

API REST desenvolvida em .NET para gerenciamento da esteira de contratos de locação de imóveis.

O sistema controla toda a jornada de uma proposta de locação, garantindo integridade de dados e respeito às regras de negócio.

# 🚀 Tecnologias Utilizadas
.NET 8 (LTS)
ASP.NET Core Web API
Entity Framework Core
PostgreSQL
Docker / Docker Compose
Swagger (Swashbuckle)
⚙️ Como configurar o projeto
Pré-requisitos
.NET 8 SDK instalado
Docker Desktop (opcional, para execução via container)
Configuração do banco (execução local)
Criar um banco PostgreSQL com o nome:

rental

Configurar a connection string no arquivo:

Api/appsettings.json

Conteúdo:

{
  "ConnectionStrings": {
    "Default": "Host=localhost;Database=rental;Username=postgres;Password=postgres"
  }
}

# ▶️ Como rodar o projeto
🔹 Opção 1 — Com Docker (recomendado)

Executar:

docker-compose up --build

Acessar:

http://localhost:5000/swagger

🔹 Opção 2 — Local (sem Docker)
Aplicar migrations:

dotnet ef database update -p Infrastructure -s Api

Executar a aplicação:

dotnet run --project Api

Acessar:

http://localhost:5191/swagger

# 🧪 Como testar o projeto

Fluxo básico de teste:

Criar um imóvel (POST /properties)
Criar um cliente (POST /customers)
Criar uma proposta (POST /proposals)
Atualizar o status da proposta (PUT /proposals/{id}/status)
Consultar histórico (GET /proposals/{id}/history)
# 🔄 Regras de negócio
Um imóvel só pode receber proposta se estiver Disponível
Ao criar proposta → imóvel passa para Em Negociação
Não é permitido pular etapas do fluxo
Ao atingir ATIVO → imóvel passa para Alugado
Se Cancelada ou Reprovada → imóvel volta para Disponível
# 🔁 Fluxo da proposta (máquina de estados)

NOVA → ANALISE_CREDITO → CONTRATO_EMITIDO → ASSINADO → ATIVO

Fluxos alternativos:

REPROVADA
CANCELADA
📜 Histórico de transições

Cada mudança de status é registrada com:

Status anterior
Novo status
Data e hora

Endpoint:

GET /proposals/{id}/history

# 🧠 Decisões de design
🔹 Arquitetura em camadas

O projeto foi dividido em:

Domain
Application
Infrastructure
API

Motivo:
Separação de responsabilidades, melhor organização e facilidade de manutenção.

🔹 Máquina de estados no domínio

A lógica de transição de status foi implementada na entidade de domínio.

Motivo:
Garantir que as regras de negócio não possam ser burladas pela API ou por chamadas externas.

🔹 Controle de concorrência

Foi utilizado lock pessimista com SELECT FOR UPDATE, dentro de uma transação.

Motivo:
Evitar que duas requisições simultâneas criem propostas para o mesmo imóvel disponível.

🔹 Persistência com EF Core + PostgreSQL

Motivo:

EF Core pela produtividade e integração com .NET
PostgreSQL pela robustez e suporte a concorrência
🔹 Histórico (Audit Trail)

Implementado para registrar todas as mudanças de estado.

Motivo:
Garantir rastreabilidade e facilitar auditoria do sistema.

# 💡 Diferenciais implementados
Controle de concorrência real
Máquina de estados robusta
Histórico completo de transições
Arquitetura em camadas
Docker ready
Migrations automáticas
# 👨‍💻 Autor

Projeto desenvolvido como desafio técnico.