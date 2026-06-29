# Arquitetura Proposta no Microsoft Azure

## 1. Objetivo

Este documento descreve uma arquitetura no Microsoft Azure adequada para a Plataforma Musical.

A proposta considera a estrutura atual da solução, formada por:

* uma aplicação ASP.NET Core MVC;
* uma ASP.NET Core Web API;
* um banco de dados relacional;
* arquivos de áudio, capas e imagens;
* comunicação entre o MVC e a API.

A arquitetura foi definida para demonstrar o atendimento aos seguintes critérios da rubrica:

1. O aluno demonstrou compreender o Microsoft Azure?
2. O aluno demonstrou compreender os serviços de armazenamento de dados do Microsoft Azure?
3. O aluno demonstrou compreender o serviço de SQL do Microsoft Azure?
4. O aluno demonstrou compreender o serviço de aplicativos web do Microsoft Azure?

## 2. Visão geral do Microsoft Azure

O Microsoft Azure é uma plataforma de computação em nuvem que oferece serviços de hospedagem, banco de dados, armazenamento, redes, segurança, monitoramento e integração.

Em vez de manter servidores físicos próprios, uma aplicação pode utilizar recursos disponibilizados pela plataforma conforme sua necessidade.

A Plataforma Musical utiliza, na arquitetura proposta, principalmente serviços do modelo PaaS, ou Plataforma como Serviço.

No modelo PaaS, a equipe continua responsável por:

* desenvolver a aplicação;
* configurar o ambiente;
* publicar novas versões;
* definir regras de acesso;
* administrar os dados da aplicação.

O provedor de nuvem fica responsável por grande parte da infraestrutura que sustenta os serviços, incluindo manutenção da plataforma, disponibilidade dos recursos e atualizações do ambiente gerenciado.

## 3. Arquitetura proposta

```mermaid
flowchart LR
    U[Usuário<br/>Navegador]

    MVC[Azure App Service<br/>ASP.NET Core MVC]

    API[Azure App Service<br/>ASP.NET Core Web API]

    SQL[(Azure SQL Database)]

    BLOB[(Azure Blob Storage<br/>Áudios, capas e imagens)]

    MON[Azure Monitor<br/>Application Insights]

    U -->|HTTPS| MVC
    MVC -->|HTTPS e JSON| API
    API -->|Entity Framework Core| SQL
    API -->|Leitura dos arquivos e URLs| BLOB

    MVC -. Telemetria .-> MON
    API -. Telemetria .-> MON
```

## 4. Fluxo principal da aplicação

O funcionamento proposto ocorre da seguinte forma:

1. o usuário acessa a aplicação ASP.NET Core MVC por meio do navegador;
2. o MVC é hospedado em um Azure App Service;
3. o MVC envia requisições HTTP para a Web API;
4. a Web API é hospedada em outro Azure App Service;
5. a API executa os serviços e regras da aplicação;
6. a API utiliza o Entity Framework Core para acessar o Azure SQL Database;
7. os caminhos ou endereços dos arquivos de mídia ficam registrados no banco;
8. os arquivos de áudio, capas e imagens ficam armazenados no Azure Blob Storage;
9. o Azure Monitor e o Application Insights recebem dados de telemetria do MVC e da API.

A separação do MVC e da API em aplicações diferentes preserva a organização atual da solução e permite configurar, publicar e dimensionar cada aplicação de maneira independente.

## 5. Azure App Service

### 5.1 Finalidade

O Azure App Service é o serviço escolhido para hospedar:

* a aplicação ASP.NET Core MVC;
* a ASP.NET Core Web API.

O App Service é adequado para aplicações web e APIs e permite publicar projetos .NET sem que seja necessário administrar diretamente uma máquina virtual ou instalar manualmente um servidor web.

### 5.2 Organização proposta

Seriam criados dois recursos:

```text
App Service — Plataforma Musical MVC
App Service — Plataforma Musical API
```

O primeiro receberia o projeto:

```text
PlataformaMusical.Apresentacao.Mvc
```

O segundo receberia:

```text
PlataformaMusical.Api
```

### 5.3 Comunicação

O MVC deixaria de utilizar o endereço local:

```text
http://localhost:5042/
```

A configuração passaria a utilizar o endereço HTTPS público da API hospedada no Azure.

Essa configuração seria informada ao MVC por uma configuração do App Service, sem deixar o endereço fixo diretamente no código-fonte.

A API também receberia sua string de conexão por configuração do ambiente.

### 5.4 Benefícios para o projeto

O Azure App Service oferece uma plataforma apropriada para:

* hospedar aplicações ASP.NET Core;
* hospedar APIs REST;
* utilizar HTTPS;
* configurar variáveis e segredos de ambiente;
* realizar novas publicações;
* aumentar ou reduzir os recursos de hospedagem;
* integrar a aplicação com ferramentas de monitoramento.

### 5.5 Correspondência com o projeto local

Aplicação MVC:

```text
PlataformaMusical.Apresentacao.Mvc/Program.cs
PlataformaMusical.Apresentacao.Mvc/appsettings.json
PlataformaMusical.Apresentacao.Mvc/Servicos/Api/ClienteApi.cs
```

Web API:

```text
PlataformaMusical.Api/Program.cs
PlataformaMusical.Api/Controllers
PlataformaMusical.Api/appsettings.json
```

## 6. Azure SQL Database

### 6.1 Finalidade

O Azure SQL Database é o serviço escolhido para armazenar os dados relacionais da Plataforma Musical.

Ele é adequado porque o projeto já utiliza:

* SQL Server;
* Entity Framework Core;
* tabelas relacionais;
* chaves primárias e estrangeiras;
* índices;
* transações;
* migrations.

### 6.2 Dados armazenados

O Azure SQL Database armazenaria:

* usuários;
* planos;
* assinaturas;
* transações;
* bandas;
* álbuns;
* músicas;
* músicas favoritas;
* bandas favoritas;
* listas de reprodução;
* itens das listas de reprodução.

Os arquivos físicos de áudio e imagem não seriam armazenados no banco.

O banco manteria somente os caminhos, identificadores ou endereços necessários para localizar esses arquivos no serviço de armazenamento.

### 6.3 Alteração da conexão

No ambiente local, a aplicação utiliza SQL Server Express LocalDB.

No Azure, a configuração:

```text
ConnectionStrings__ConexaoPrincipal
```

receberia a string de conexão do Azure SQL Database.

O código da aplicação continuaria utilizando:

* `ContextoPlataformaMusical`;
* Entity Framework Core;
* repositories;
* migrations;
* unidade de trabalho.

A principal mudança seria a configuração do servidor de banco de dados.

### 6.4 Migrations

As migrations existentes poderiam ser aplicadas ao Azure SQL Database para criar a estrutura das tabelas e inserir a carga inicial.

Migrations atuais:

```text
PlataformaMusical.Infraestrutura/Dados/Migracoes/20260628050951_CriacaoInicial.cs
PlataformaMusical.Infraestrutura/Dados/Migracoes/20260628061318_AdicionaCargaInicial.cs
PlataformaMusical.Infraestrutura/Dados/Migracoes/20260629065615_AdicionaUsuarioDemonstracao.cs
```

Contexto do Entity Framework:

```text
PlataformaMusical.Infraestrutura/Dados/ContextoPlataformaMusical.cs
```

Configuração da infraestrutura:

```text
PlataformaMusical.Infraestrutura/Configuracoes/ConfiguracaoDaInfraestrutura.cs
Método: AdicionarInfraestrutura
```

## 7. Azure Blob Storage

### 7.1 Finalidade

O Azure Blob Storage é o serviço escolhido para os arquivos da Plataforma Musical.

Ele é apropriado para dados não estruturados, como:

* arquivos de áudio;
* capas de álbuns;
* imagens das bandas.

No projeto local, esses arquivos ficam em:

```text
PlataformaMusical.Api/wwwroot/midias
```

Na arquitetura em nuvem, eles seriam transferidos para contêineres do Blob Storage.

### 7.2 Organização sugerida

Uma possível organização seria:

```text
Conta de armazenamento
└── Contêiner: midias
    ├── audios
    ├── capas
    └── bandas
```

Também seria possível utilizar contêineres separados:

```text
audios
capas
imagens-bandas
```

### 7.3 Referências armazenadas no banco

As entidades já possuem propriedades apropriadas para armazenar referências aos arquivos:

```text
Banda.CaminhoImagem
Album.CaminhoCapa
Musica.CaminhoArquivo
```

Em vez de caminhos locais, essas propriedades poderiam receber:

* a URL do blob;
* o caminho relativo dentro do contêiner;
* um identificador utilizado pela API para montar a URL final.

### 7.4 Segurança de acesso

O acesso aos arquivos pode ser definido conforme a necessidade.

Arquivos públicos poderiam ser servidos por uma URL de leitura.

Arquivos privados poderiam exigir uma autorização temporária ou acesso realizado pela própria API.

A escolha dependeria das regras de negócio da plataforma.

### 7.5 Correspondência com o domínio

```text
PlataformaMusical.Dominio/Entidades/Banda.cs
Propriedade: CaminhoImagem

PlataformaMusical.Dominio/Entidades/Album.cs
Propriedade: CaminhoCapa

PlataformaMusical.Dominio/Entidades/Musica.cs
Propriedade: CaminhoArquivo
```

## 8. Azure Monitor e Application Insights

O Application Insights pode ser utilizado para observar o comportamento do MVC e da API.

Ele permitiria acompanhar informações como:

* quantidade de requisições;
* tempo de resposta;
* falhas da aplicação;
* exceções;
* dependências externas;
* chamadas entre o MVC e a API;
* chamadas da API ao banco;
* disponibilidade e desempenho.

Na arquitetura proposta, o MVC e a API enviariam telemetria para o Application Insights.

Isso ajudaria a localizar problemas que poderiam não ocorrer durante a execução local.

## 9. Configurações e informações sensíveis

Informações sensíveis não devem ser gravadas diretamente no repositório público.

Entre elas estão:

* string de conexão do Azure SQL Database;
* credenciais da conta de armazenamento;
* chaves de acesso;
* tokens;
* identificadores de conexão do Application Insights;
* segredos utilizados em produção.

Esses valores seriam configurados no ambiente dos serviços do Azure.

O código poderia continuar utilizando o sistema de configuração do ASP.NET Core para ler esses valores.

Exemplo de leitura já existente:

```text
PlataformaMusical.Api/Program.cs
Configuração: ConnectionStrings:ConexaoPrincipal
```

Exemplo de configuração da URL da API no MVC:

```text
PlataformaMusical.Apresentacao.Mvc/appsettings.json
Configuração: ApiPlataformaMusical:UrlBase
```

## 10. Relação entre o ambiente local e o Azure

| Componente local                          | Serviço proposto no Azure              |
| ----------------------------------------- | -------------------------------------- |
| ASP.NET Core MVC executado localmente     | Azure App Service para o MVC           |
| ASP.NET Core Web API executada localmente | Azure App Service para a API           |
| SQL Server Express LocalDB                | Azure SQL Database                     |
| Pasta `wwwroot/midias`                    | Azure Blob Storage                     |
| Logs exibidos localmente                  | Azure Monitor e Application Insights   |
| `appsettings.json` de desenvolvimento     | Configurações de ambiente dos serviços |

A arquitetura em nuvem mantém a separação já existente entre apresentação, API, aplicação, domínio e infraestrutura.

## 11. Atendimento aos critérios do Microsoft Azure

### 11.1 Compreensão do Microsoft Azure

A arquitetura demonstra a utilização de uma plataforma de nuvem para disponibilizar aplicações, banco de dados, arquivos e monitoramento.

Ela separa cada responsabilidade em um serviço apropriado e utiliza recursos gerenciados.

### 11.2 Compreensão dos serviços de armazenamento de dados

O projeto diferencia dois tipos de armazenamento:

* dados relacionais no Azure SQL Database;
* arquivos não estruturados no Azure Blob Storage.

Essa separação evita armazenar arquivos de áudio e imagens como conteúdo binário no banco relacional.

### 11.3 Compreensão do serviço de SQL

O Azure SQL Database é utilizado para substituir o SQL Server Express LocalDB no ambiente em nuvem.

A estrutura relacional, o Entity Framework Core, os repositories, os índices e as migrations continuam sendo utilizados.

### 11.4 Compreensão do serviço de aplicativos web

O Azure App Service é utilizado para hospedar separadamente o MVC e a Web API.

O MVC recebe as requisições do navegador e consome a API por HTTPS.

A API executa os casos de uso e acessa os serviços de dados.

## 12. Conclusão

A arquitetura proposta preserva a estrutura da Plataforma Musical e associa cada componente ao serviço de nuvem mais adequado:

```text
MVC → Azure App Service
API → Azure App Service
Dados relacionais → Azure SQL Database
Arquivos de mídia → Azure Blob Storage
Monitoramento → Azure Monitor e Application Insights
```
