# Sistema de Notas de Alunos

projeto para desafio dti - Enterprise Inari.
 
Desenvolvedora: Lilith Fernandes Patrocínio

---
## Tecnologias Utilizadas
### Backend
- ASP.NET Core
- Entity Framework Core
- PostgreSQL
### Frontend
- React
- Vite
- TypeScript
- Tailwind CSS
### Infraestrutura
- Docker
- Docker Compose
- Nginx
---
## Instruções para Executar o Sistema

### Pré-requisitos
- Docker
- Docker Compose

### Execução
1. Clone o repositório:
   ```bash
   git clone https://github.com/LilithFernandesP/Desafio-Dti-Digital-Inari.git
2. Construa e execute os containers:
    ```bash
    docker compose build 
    docker compose up
   
3. Acesse os serviços:

Frontend: http://localhost:3000

Backend (Swagger): http://localhost:5146/swagger

PgAdmin: http://localhost:5050

LOGIN PGADMIN

Email: admin@admin.com

Senha: admin

adicionar server - host: sistemadenotas-db
username: postgres; password: postgres
As migrations do banco de dados são aplicadas automaticamente na inicialização da API.

# Premissas Assumidas

Pela descrição do projeto, decidi fazer em formato de Api rest, utilizando desenvolvimento em camadas. Com controller, repository, entity, dto, service. Com persistencia em postgresql rodando somente em docker

Como parecia um sistema simples, resolvir criar apenas duas entidades, Nota e Aluno. seguindo os principios de POO, Ambos guardam apenas o que é necessário. Todas as camadas realizam funcionalidades com alto nível de abstração
escrevi o modelo do banco em mermaid e defini os requisitos principais com base no texto.
além das funcionalidades principais, aproveitei meu conhecimento com pesquisa query, para desenvolver um sistema de pesquisa de aluno, que funciona tanto com matrícula quanto com nome

![img.png](img.png)

grande parte da funcionalidade foi resolvida utilizando LINQ, uma biblioteca para realizar pesquisa em List. 

# Decisões de Projeto

O backend foi feito em c# como foi pedido, todo o código está comentado e segui as regras de SOLID, código limpo e boas práticas para cada passo.
Alguns detalhes técnicos eu não tinha conhecimento e utilizei IA para resolver, como a configuração de cors e como fazer o Services funcionar parecido com o java springboot (onde eu aprendi api inicialmente)
Utilizei DTOs para expor apenas o necessário para fora da api, garantindo segurança. 
no futuro tenho vontade de aprofundar meu conhecimento em testes e segurança para proteger melhor o sistema como jwt e evitar sql injection

# Funcionalidades Implementadas

Listagem de alunos

Busca por nome ou matrícula

Busca sem distinção entre letras maiúsculas e minúsculas

Exibição de notas, média e frequência

Listagem de alunos acima da média da turma

Listagem de alunos com frequência abaixo de 75%

Persistência em banco de dados relacional

diversas garantias de regras de negócio (como range no db_context e dto)

Interface responsiva, simples e pensando em engenharia cognitiva e semiótica
