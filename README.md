# Plataforma Musical

Projeto final da disciplina **Sistemas Web com ASP.NET**, desenvolvido como parte da Pós-Graduação MIT em Engenharia de Software com .NET.

## Sobre o projeto

A Plataforma Musical é uma aplicação web para consulta de bandas, álbuns e músicas.

O sistema permite cadastrar usuários, realizar login, pesquisar conteúdos, favoritar músicas e bandas, criar listas de reprodução, contratar planos e consultar o histórico de transações simuladas.

A solução possui uma ASP.NET Core Web API consumida por uma aplicação ASP.NET Core MVC.

## Funcionalidades

* cadastro de usuário;
* login e logout com sessão;
* consulta ao catálogo musical;
* pesquisa de bandas e músicas;
* músicas e bandas favoritas;
* criação de listas de reprodução;
* inclusão e remoção de músicas nas listas;
* consulta aos planos disponíveis;
* contratação e troca de plano;
* autorização simulada da transação;
* consulta da assinatura atual;
* histórico de transações aprovadas e negadas.

O botão de reprodução é apenas visual. Os arquivos de áudio utilizados na demonstração ficam armazenados no projeto da Web API, enquanto o banco de dados mantém somente seus caminhos relativos.

## Tecnologias

* .NET 9;
* ASP.NET Core Web API;
* ASP.NET Core MVC;
* Entity Framework Core 9;
* SQL Server Express LocalDB;
* Razor Views;
* Bootstrap;
* Git e GitHub.

## Arquitetura

A solução está dividida nos seguintes projetos:

* `PlataformaMusical.Api`: endpoints HTTP e tratamento das requisições da API;
* `PlataformaMusical.Apresentacao.Mvc`: interface web e consumo da API;
* `PlataformaMusical.Aplicacao`: serviços, contratos e casos de uso;
* `PlataformaMusical.Dominio`: entidades, enumerações e regras de negócio;
* `PlataformaMusical.Infraestrutura`: Entity Framework Core, SQL Server, repositórios, segurança e integrações simuladas.

A comunicação entre as camadas utiliza interfaces e injeção de dependência.

## Banco de dados

A aplicação utiliza SQL Server Express LocalDB.

Nome do banco:

```text
PlataformaMusical
```

A estrutura e a carga inicial são controladas pelas migrations:

```text
20260628050951_CriacaoInicial
20260628061318_AdicionaCargaInicial
20260629065615_AdicionaUsuarioDemonstracao
```

## Preparação do ambiente

Na raiz da solução, restaure as dependências e as ferramentas locais:

```powershell
dotnet restore
dotnet tool restore
```

Crie ou atualize o banco de dados:

```powershell
dotnet ef database update `
    --project .\PlataformaMusical.Infraestrutura `
    --startup-project .\PlataformaMusical.Api
```

## Execução

A Web API e o MVC devem permanecer em execução ao mesmo tempo.

Em um terminal, execute a API:

```powershell
dotnet run `
    --project .\PlataformaMusical.Api `
    --launch-profile http
```

Endereço da API:

```text
http://localhost:5042
```

Em outro terminal, execute o MVC:

```powershell
dotnet run `
    --project .\PlataformaMusical.Apresentacao.Mvc `
    --launch-profile http
```

Endereço da aplicação:

```text
http://localhost:5193
```

## Conta de demonstração

```text
E-mail: usuario.demo@plataformamusical.local
Senha: Senha123
```

## Autorização simulada

A contratação de planos utiliza um gateway simulado.

* nomes que contêm a palavra `Negado` produzem uma transação negada;
* os demais nomes produzem uma transação aprovada;
* uma transação aprovada cria ou atualiza a assinatura;
* uma transação negada fica registrada, mas não ativa uma assinatura.

Essa regra permite demonstrar os dois resultados de forma previsível.

## Microsoft Azure

A arquitetura proposta utiliza:

* Azure App Service para hospedar o MVC;
* Azure App Service para hospedar a Web API;
* Azure SQL Database para o banco relacional;
* Azure Blob Storage para arquivos de áudio, capas e imagens;
* Azure Application Insights para monitoramento.

A justificativa detalhada dessa arquitetura será apresentada na documentação do projeto.

## Atendimento à rubrica

Esta seção relaciona cada critério da rubrica com sua respectiva implementação e localização no repositório.

### 1. Desenvolvimento de sistemas web e utilização de arquiteturas em camadas

#### 1.1 O aluno desenvolveu a camada de apresentação da aplicação?

**Resposta:** Sim — atendido.

**Evidência:** A solução possui uma aplicação ASP.NET Core MVC responsável pela interface web, autenticação por sessão, formulários, navegação e consumo da Web API. A API também possui controllers responsáveis pela exposição dos endpoints HTTP.

**Localização:**

* `PlataformaMusical.Apresentacao.Mvc/Controllers`

  * controllers da interface MVC;
* `PlataformaMusical.Apresentacao.Mvc/Views`

  * páginas Razor da aplicação;
* `PlataformaMusical.Apresentacao.Mvc/Views/Shared/_Layout.cshtml`

  * layout e navegação principal;
* `PlataformaMusical.Apresentacao.Mvc/Servicos/Api/ClienteApi.cs`

  * classe `ClienteApi`;
  * métodos responsáveis pelo consumo HTTP da Web API;
* `PlataformaMusical.Api/Controllers`

  * controllers responsáveis pelos endpoints da Web API;
* `PlataformaMusical.Apresentacao.Mvc/Program.cs`

  * configuração do MVC, sessão e cliente HTTP;
* `PlataformaMusical.Api/Program.cs`

  * configuração da Web API e mapeamento dos controllers.

#### 1.2 O aluno desenvolveu a camada de serviços da aplicação?

**Resposta:** Sim — atendido.

**Evidência:** Os casos de uso são implementados por serviços de aplicação, definidos por interfaces e separados dos controllers e dos repositórios.

**Localização:**

* `PlataformaMusical.Aplicacao/Interfaces/Servicos`

  * contratos dos serviços de aplicação;
* `PlataformaMusical.Aplicacao/Servicos/ServicoDeCadastroDeUsuario.cs`

  * classe `ServicoDeCadastroDeUsuario`;
  * método `CadastrarAsync`;
* `PlataformaMusical.Aplicacao/Servicos/ServicoDeAutenticacao.cs`

  * classe `ServicoDeAutenticacao`;
* `PlataformaMusical.Aplicacao/Servicos/ServicoDeCatalogo.cs`

  * classe `ServicoDeCatalogo`;
* `PlataformaMusical.Aplicacao/Servicos/ServicoDeFavoritos.cs`

  * classe `ServicoDeFavoritos`;
* `PlataformaMusical.Aplicacao/Servicos/ServicoDeListasReproducao.cs`

  * classe `ServicoDeListasReproducao`;
* `PlataformaMusical.Aplicacao/Servicos/ServicoDeContratacaoDePlano.cs`

  * classe `ServicoDeContratacaoDePlano`;
  * métodos `ContratarAsync`, `RegistrarAprovacaoAsync` e `RegistrarNegacaoAsync`;
* `PlataformaMusical.Aplicacao/Configuracoes/ConfiguracaoDaAplicacao.cs`

  * classe `ConfiguracaoDaAplicacao`;
  * método `AdicionarAplicacao`.

#### 1.3 O aluno desenvolveu a camada de negócios da aplicação?

**Resposta:** Sim — atendido.

**Evidência:** As entidades do domínio encapsulam dados, validações e comportamentos relacionados aos usuários, catálogo, planos, assinaturas, transações, favoritos e listas de reprodução.

**Localização:**

* `PlataformaMusical.Dominio/Entidades/Usuario.cs`

  * classe `Usuario`;
  * métodos `AlterarNome`, `AlterarEmail` e `AtualizarSenhaHash`;
* `PlataformaMusical.Dominio/Entidades/Plano.cs`

  * classe `Plano`;
* `PlataformaMusical.Dominio/Entidades/Assinatura.cs`

  * classe `Assinatura`;
  * métodos `Ativar`, `Inativar` e `Encerrar`;
* `PlataformaMusical.Dominio/Entidades/Transacao.cs`

  * classe `Transacao`;
  * métodos de fábrica `CriarAprovada` e `CriarNegada`;
* `PlataformaMusical.Dominio/Entidades/Banda.cs`;
* `PlataformaMusical.Dominio/Entidades/Album.cs`;
* `PlataformaMusical.Dominio/Entidades/Musica.cs`;
* `PlataformaMusical.Dominio/Entidades/MusicaFavorita.cs`;
* `PlataformaMusical.Dominio/Entidades/BandaFavorita.cs`;
* `PlataformaMusical.Dominio/Entidades/ListaReproducao.cs`;
* `PlataformaMusical.Dominio/Entidades/ItemListaReproducao.cs`;
* `PlataformaMusical.Dominio/Enumeracoes/SituacaoAssinatura.cs`;
* `PlataformaMusical.Dominio/Enumeracoes/SituacaoTransacao.cs`;
* `PlataformaMusical.Dominio/Excecoes/ExcecaoDeDominio.cs`;
* `documentacao/diagrama-de-dominio.md`

  * diagrama e descrição das regras do domínio.

#### 1.4 O aluno desenvolveu a camada de acesso a dados da aplicação?

**Resposta:** Sim — atendido.

**Evidência:** A camada de infraestrutura contém o contexto do Entity Framework Core, configurações das entidades, repositórios e unidade de trabalho.

**Localização:**

* `PlataformaMusical.Infraestrutura/Dados/ContextoPlataformaMusical.cs`

  * classe `ContextoPlataformaMusical`;
* `PlataformaMusical.Infraestrutura/Dados/Configuracoes`

  * classes que implementam `IEntityTypeConfiguration`;
* `PlataformaMusical.Infraestrutura/Repositorios`

  * implementações dos repositórios;
* `PlataformaMusical.Dominio/Interfaces/Repositorios`

  * contratos dos repositórios;
* `PlataformaMusical.Dominio/Interfaces/IUnidadeDeTrabalho.cs`

  * interface `IUnidadeDeTrabalho`;
* `PlataformaMusical.Infraestrutura/Configuracoes/ConfiguracaoDaInfraestrutura.cs`

  * classe `ConfiguracaoDaInfraestrutura`;
  * método `AdicionarInfraestrutura`.

### 2. Projetar aplicativos web com ASP.NET MVC e Web API

#### 2.1 O aluno desenvolveu o módulo de cadastro e login?

**Resposta:** Sim — atendido.

**Evidência:** A aplicação permite criar usuários, validar e-mails e senhas, armazenar o hash da senha, realizar login, manter a sessão e efetuar logout. O cadastro autentica automaticamente o usuário criado.

**Localização:**

* `PlataformaMusical.Apresentacao.Mvc/Controllers/AutenticacaoController.cs`

  * classe `AutenticacaoController`;
  * actions `Login`, `Cadastro` e `Sair`;
  * método `ArmazenarUsuarioNaSessao`;
* `PlataformaMusical.Apresentacao.Mvc/Views/Autenticacao/Login.cshtml`;
* `PlataformaMusical.Apresentacao.Mvc/Views/Autenticacao/Cadastro.cshtml`;
* `PlataformaMusical.Apresentacao.Mvc/Models/Autenticacao`;
* `PlataformaMusical.Apresentacao.Mvc/Models/Usuarios`;
* `PlataformaMusical.Apresentacao.Mvc/Sessao/ChavesDaSessao.cs`;
* `PlataformaMusical.Api/Controllers/UsuariosController.cs`

  * action `CadastrarAsync`;
* `PlataformaMusical.Api/Controllers/AutenticacaoController.cs`

  * endpoint de login;
* `PlataformaMusical.Aplicacao/Servicos/ServicoDeCadastroDeUsuario.cs`

  * método `CadastrarAsync`;
* `PlataformaMusical.Aplicacao/Servicos/ServicoDeAutenticacao.cs`;
* `PlataformaMusical.Infraestrutura/Seguranca/ProvedorDeHashDeSenha.cs`;
* `PlataformaMusical.Dominio/Entidades/Usuario.cs`.

#### 2.2 O aluno desenvolveu o módulo de transação?

**Resposta:** Sim — atendido.

**Evidência:** O usuário pode visualizar planos, contratar ou trocar de plano e consultar o histórico de transações. O gateway simulado pode aprovar ou negar a autorização. Uma aprovação cria uma nova assinatura e encerra a anterior; uma negação fica registrada sem ativar uma assinatura.

**Localização:**

* `PlataformaMusical.Apresentacao.Mvc/Controllers/PlanosController.cs`

  * classe `PlanosController`;
  * actions `Index` e `Contratar`;
* `PlataformaMusical.Apresentacao.Mvc/Views/Planos/Index.cshtml`

  * planos, assinatura atual e histórico de transações;
* `PlataformaMusical.Api/Controllers/PlanosController.cs`

  * action `ListarAsync`;
* `PlataformaMusical.Api/Controllers/AssinaturasController.cs`

  * action `ContratarAsync`;
* `PlataformaMusical.Api/Controllers/UsuariosController.cs`

  * actions `ObterAssinaturaAtualAsync` e `ListarTransacoesAsync`;
* `PlataformaMusical.Aplicacao/Servicos/ServicoDeContratacaoDePlano.cs`

  * métodos `ContratarAsync`, `RegistrarAprovacaoAsync`, `RegistrarNegacaoAsync` e `GerarCodigoDeAutorizacao`;
* `PlataformaMusical.Infraestrutura/Integracoes/Transacoes/GatewayDeAutorizacaoDeTransacaoSimulado.cs`

  * método `AutorizarAsync`;
* `PlataformaMusical.Dominio/Entidades/Assinatura.cs`;
* `PlataformaMusical.Dominio/Entidades/Transacao.cs`.

#### 2.3 O aluno desenvolveu o módulo de busca de música?

**Resposta:** Sim — atendido.

**Evidência:** A interface possui um campo de pesquisa que consulta a Web API e apresenta resultados de bandas e músicas. A busca é executada de forma assíncrona no banco de dados, com limitação de resultados e índices nos campos pesquisados.

**Localização:**

* `PlataformaMusical.Apresentacao.Mvc/Controllers/CatalogoController.cs`

  * classe `CatalogoController`;
  * action responsável pela busca;
* `PlataformaMusical.Apresentacao.Mvc/Views/Catalogo/Busca.cshtml`;
* `PlataformaMusical.Apresentacao.Mvc/Models/Catalogo/BuscaCatalogoViewModel.cs`;
* `PlataformaMusical.Apresentacao.Mvc/Models/Catalogo/ResultadoBuscaApiResposta.cs`;
* `PlataformaMusical.Apresentacao.Mvc/Views/Shared/_Layout.cshtml`

  * formulário de pesquisa do cabeçalho;
* `PlataformaMusical.Api/Controllers/CatalogoController.cs`

  * endpoint `GET /api/catalogo/busca`;
* `PlataformaMusical.Aplicacao/Servicos/ServicoDeCatalogo.cs`

  * classe `ServicoDeCatalogo`;
  * rotina de pesquisa de bandas e músicas;
* `PlataformaMusical.Infraestrutura/Repositorios/RepositorioDeBandas.cs`;
* `PlataformaMusical.Infraestrutura/Repositorios/RepositorioDeMusicas.cs`;
* `PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDaBanda.cs`

  * índice sobre `Banda.Nome`;
* `PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDaMusica.cs`

  * índice sobre `Musica.Titulo`;
* `documentacao/casos-de-uso.md`

  * seção `UC09 — Pesquisar bandas e músicas`.

#### 2.4 O aluno desenvolveu o módulo de favoritar música?

**Resposta:** Sim — atendido.

**Evidência:** O usuário autenticado pode favoritar e desfavoritar músicas e bandas, consultar seus favoritos e realizar essas ações a partir do catálogo e da busca.

**Localização:**

* `PlataformaMusical.Apresentacao.Mvc/Controllers/FavoritosController.cs`

  * classe `FavoritosController`;
  * actions de listagem, inclusão e remoção de favoritos;
* `PlataformaMusical.Apresentacao.Mvc/Views/Favoritos/Index.cshtml`;
* `PlataformaMusical.Apresentacao.Mvc/Models/Favoritos`;
* `PlataformaMusical.Api/Controllers/FavoritosController.cs`

  * endpoints de músicas e bandas favoritas;
* `PlataformaMusical.Aplicacao/Servicos/ServicoDeFavoritos.cs`

  * classe `ServicoDeFavoritos`;
* `PlataformaMusical.Dominio/Entidades/MusicaFavorita.cs`;
* `PlataformaMusical.Dominio/Entidades/BandaFavorita.cs`;
* `PlataformaMusical.Dominio/Interfaces/Repositorios/IRepositorioDeMusicasFavoritas.cs`;
* `PlataformaMusical.Dominio/Interfaces/Repositorios/IRepositorioDeBandasFavoritas.cs`;
* `PlataformaMusical.Infraestrutura/Repositorios/RepositorioDeMusicasFavoritas.cs`;
* `PlataformaMusical.Infraestrutura/Repositorios/RepositorioDeBandasFavoritas.cs`;
* `PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDaMusicaFavorita.cs`;
* `PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDaBandaFavorita.cs`.

### 3. Implementar o acesso a dados utilizando o Entity Framework

#### 3.1 O aluno criou o modelo de acesso utilizando EF?

**Resposta:** Sim — atendido.

**Evidência:** O projeto utiliza Entity Framework Core com SQL Server, `DbContext`, `DbSet`, configurações Fluent API, relacionamentos, chaves compostas, índices e conversão das enumerações.

**Localização:**

* `PlataformaMusical.Infraestrutura/Dados/ContextoPlataformaMusical.cs`

  * classe `ContextoPlataformaMusical`;
* `PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDoUsuario.cs`;
* `PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDoPlano.cs`;
* `PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDaAssinatura.cs`;
* `PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDaTransacao.cs`;
* `PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDaBanda.cs`;
* `PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDoAlbum.cs`;
* `PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDaMusica.cs`;
* `PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDaMusicaFavorita.cs`;
* `PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDaBandaFavorita.cs`;
* `PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDaListaReproducao.cs`;
* `PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDoItemListaReproducao.cs`;
* `PlataformaMusical.Infraestrutura/Configuracoes/ConfiguracaoDaInfraestrutura.cs`

  * chamada `UseSqlServer`.

#### 3.2 O aluno utilizou migrações para criar o banco de dados?

**Resposta:** Sim — atendido.

**Evidência:** A criação da estrutura e a inserção dos dados iniciais são controladas por migrations do Entity Framework Core.

**Localização:**

* `PlataformaMusical.Infraestrutura/Dados/Migracoes/20260629065615_AdicionaUsuarioDemonstracao.cs`
  * inserção condicional da conta de demonstração;

* `PlataformaMusical.Infraestrutura/Dados/Migracoes/20260629065615_AdicionaUsuarioDemonstracao.Designer.cs`
  * metadados gerados pelo Entity Framework Core para a migration;

* `PlataformaMusical.Infraestrutura/Dados/Migracoes/20260628050951_CriacaoInicial.cs`

  * criação das tabelas, relacionamentos, índices e restrições;
* `PlataformaMusical.Infraestrutura/Dados/Migracoes/20260628050951_CriacaoInicial.Designer.cs`;
* `PlataformaMusical.Infraestrutura/Dados/Migracoes/20260628061318_AdicionaCargaInicial.cs`

  * carga inicial de usuários, planos, bandas, álbuns e músicas;
* `PlataformaMusical.Infraestrutura/Dados/Migracoes/20260628061318_AdicionaCargaInicial.Designer.cs`;
* `PlataformaMusical.Infraestrutura/Dados/Migracoes/ContextoPlataformaMusicalModelSnapshot.cs`;
* `documentacao/scripts/criacao-inicial.sql`

  * script SQL gerado a partir das migrations.

#### 3.3 O aluno utilizou o padrão Repository para operações de acesso a dados?

**Resposta:** Sim — atendido.

**Evidência:** As operações de persistência são abstraídas por interfaces no domínio e implementadas na infraestrutura. Os serviços da aplicação dependem das interfaces, e não diretamente do `DbContext`.

**Localização:**

* `PlataformaMusical.Dominio/Interfaces/Repositorios`

  * contratos dos repositórios;
* `PlataformaMusical.Infraestrutura/Repositorios/RepositorioDeUsuarios.cs`;
* `PlataformaMusical.Infraestrutura/Repositorios/RepositorioDePlanos.cs`;
* `PlataformaMusical.Infraestrutura/Repositorios/RepositorioDeAssinaturas.cs`;
* `PlataformaMusical.Infraestrutura/Repositorios/RepositorioDeTransacoes.cs`;
* `PlataformaMusical.Infraestrutura/Repositorios/RepositorioDeBandas.cs`;
* `PlataformaMusical.Infraestrutura/Repositorios/RepositorioDeAlbuns.cs`;
* `PlataformaMusical.Infraestrutura/Repositorios/RepositorioDeMusicas.cs`;
* `PlataformaMusical.Infraestrutura/Repositorios/RepositorioDeMusicasFavoritas.cs`;
* `PlataformaMusical.Infraestrutura/Repositorios/RepositorioDeBandasFavoritas.cs`;
* `PlataformaMusical.Infraestrutura/Repositorios/RepositorioDeListasReproducao.cs`;
* `PlataformaMusical.Infraestrutura/Repositorios/RepositorioDeItensListaReproducao.cs`;
* `PlataformaMusical.Aplicacao/Servicos`

  * serviços que recebem os contratos dos repositórios por injeção de dependência.

#### 3.4 O aluno utilizou corretamente a injeção de dependência para o acesso aos dados?

**Resposta:** Sim — atendido.

**Evidência:** O `DbContext`, a unidade de trabalho, os repositórios, o provedor de hash, o gateway simulado e os serviços de aplicação são registrados no contêiner de injeção de dependência. Os controllers e serviços recebem suas dependências pelos construtores.

**Localização:**

* `PlataformaMusical.Api/Program.cs`

  * chamadas `AdicionarAplicacao` e `AdicionarInfraestrutura`;
* `PlataformaMusical.Aplicacao/Configuracoes/ConfiguracaoDaAplicacao.cs`

  * classe `ConfiguracaoDaAplicacao`;
  * método `AdicionarAplicacao`;
  * registros `AddScoped` dos serviços;
* `PlataformaMusical.Infraestrutura/Configuracoes/ConfiguracaoDaInfraestrutura.cs`

  * classe `ConfiguracaoDaInfraestrutura`;
  * método `AdicionarInfraestrutura`;
  * registros `AddDbContext` e `AddScoped`;
* `PlataformaMusical.Aplicacao/Servicos/ServicoDeContratacaoDePlano.cs`

  * injeção dos repositórios, gateway e unidade de trabalho pelo construtor;
* `PlataformaMusical.Api/Controllers`

  * injeção dos serviços da aplicação pelos construtores.

### 4. Disponibilizar aplicativos web no Microsoft Azure

#### 4.1 O aluno demonstrou compreender o Microsoft Azure?

**Resposta:** Sim — atendido.

**Evidência:** A documentação propõe uma arquitetura em nuvem baseada em serviços gerenciados do Azure e explica a responsabilidade de cada componente, o fluxo de comunicação, as configurações e a relação entre o ambiente local e a nuvem.

**Localização:**

* `documentacao/arquitetura-azure.md`

  * seção `2. Visão geral do Microsoft Azure`;
  * seção `3. Arquitetura proposta`;
  * seção `4. Fluxo principal da aplicação`;
  * seção `10. Relação entre o ambiente local e o Azure`;
  * seção `11.1 Compreensão do Microsoft Azure`.

#### 4.2 O aluno demonstrou compreender os serviços de armazenamento de dados do Microsoft Azure?

**Resposta:** Sim — atendido.

**Evidência:** A documentação diferencia dados relacionais de arquivos não estruturados. Os dados do sistema são destinados ao Azure SQL Database, enquanto áudios, capas e imagens são destinados ao Azure Blob Storage.

**Localização:**

* `documentacao/arquitetura-azure.md`

  * seção `6. Azure SQL Database`;
  * seção `7. Azure Blob Storage`;
  * seção `7.2 Organização sugerida`;
  * seção `7.3 Referências armazenadas no banco`;
  * seção `7.4 Segurança de acesso`;
  * seção `11.2 Compreensão dos serviços de armazenamento de dados`;
* `PlataformaMusical.Api/wwwroot/midias`

  * armazenamento local atual dos arquivos;
* `PlataformaMusical.Dominio/Entidades/Banda.cs`

  * propriedade `CaminhoImagem`;
* `PlataformaMusical.Dominio/Entidades/Album.cs`

  * propriedade `CaminhoCapa`;
* `PlataformaMusical.Dominio/Entidades/Musica.cs`

  * propriedade `CaminhoArquivo`.

#### 4.3 O aluno demonstrou compreender o serviço de SQL do Microsoft Azure?

**Resposta:** Sim — atendido.

**Evidência:** O Azure SQL Database é proposto como substituto do SQL Server Express LocalDB no ambiente de nuvem. A documentação explica a string de conexão, o uso do Entity Framework Core, repositories, migrations, tabelas, índices e dados relacionais.

**Localização:**

* `documentacao/arquitetura-azure.md`

  * seção `6. Azure SQL Database`;
  * seção `6.2 Dados armazenados`;
  * seção `6.3 Alteração da conexão`;
  * seção `6.4 Migrations`;
  * seção `11.3 Compreensão do serviço de SQL`;
* `PlataformaMusical.Api/Program.cs`

  * leitura de `ConnectionStrings:ConexaoPrincipal`;
* `PlataformaMusical.Api/appsettings.json`

  * configuração local `ConnectionStrings`;
* `PlataformaMusical.Infraestrutura/Configuracoes/ConfiguracaoDaInfraestrutura.cs`

  * método `AdicionarInfraestrutura`;
  * chamada `UseSqlServer`;
* `PlataformaMusical.Infraestrutura/Dados/ContextoPlataformaMusical.cs`;
* `PlataformaMusical.Infraestrutura/Dados/Migracoes`.

#### 4.4 O aluno demonstrou compreender o serviço de aplicativos web do Microsoft Azure?

**Resposta:** Sim — atendido.

**Evidência:** A documentação propõe dois Azure App Services independentes: um para o MVC e outro para a Web API. Também explica a comunicação HTTPS, as configurações de ambiente, publicação, dimensionamento e monitoramento.

**Localização:**

* `documentacao/arquitetura-azure.md`

  * seção `5. Azure App Service`;
  * seção `5.2 Organização proposta`;
  * seção `5.3 Comunicação`;
  * seção `5.4 Benefícios para o projeto`;
  * seção `5.5 Correspondência com o projeto local`;
  * seção `8. Azure Monitor e Application Insights`;
  * seção `9. Configurações e informações sensíveis`;
  * seção `11.4 Compreensão do serviço de aplicativos web`;
* `PlataformaMusical.Apresentacao.Mvc/Program.cs`;
* `PlataformaMusical.Apresentacao.Mvc/appsettings.json`

  * configuração `ApiPlataformaMusical:UrlBase`;
* `PlataformaMusical.Apresentacao.Mvc/Servicos/Api/ClienteApi.cs`;
* `PlataformaMusical.Api/Program.cs`;
* `PlataformaMusical.Api/appsettings.json`.

## Documentação

* [Casos de uso](documentacao/casos-de-uso.md)
* [Diagrama de domínio](documentacao/diagrama-de-dominio.md)
* [Arquitetura proposta no Microsoft Azure](documentacao/arquitetura-azure.md)
* [Script de criação do banco](documentacao/scripts/criacao-inicial.sql)

## Autor

Thiago Oliveira
