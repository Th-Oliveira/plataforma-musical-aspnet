# Plataforma Musical

Projeto final da disciplina **Sistemas Web com ASP.NET**, desenvolvido como parte da Pós-Graduação MIT em Engenharia de Software com .NET.

## Sobre o projeto

A Plataforma Musical será uma aplicação web para consulta de bandas, álbuns e músicas. O sistema também permitirá que usuários criem contas, escolham planos de assinatura, realizem pagamentos simulados, favoritem músicas e bandas e criem listas de reprodução.

A aplicação será desenvolvida com uma ASP.NET Core Web API consumida por um frontend ASP.NET Core MVC.

## Tecnologias planejadas

* .NET 9
* ASP.NET Core Web API
* ASP.NET Core MVC
* Entity Framework Core
* SQL Server Express LocalDB
* Git e GitHub

## Arquitetura

A solução será organizada em camadas:

* `PlataformaMusical.Api`: endpoints e controladores da Web API.
* `PlataformaMusical.Apresentacao.Mvc`: interface web e consumo da API.
* `PlataformaMusical.Aplicacao`: serviços e casos de uso.
* `PlataformaMusical.Dominio`: entidades e regras de negócio.
* `PlataformaMusical.Infraestrutura`: banco de dados, Entity Framework e repositórios.

## Execução

A aplicação será executada localmente. As instruções completas de configuração, criação do banco de dados e execução serão adicionadas durante o desenvolvimento.

## Microsoft Azure

A documentação apresentará e justificará uma arquitetura proposta para implantação no Microsoft Azure, utilizando serviços adequados para aplicações web, banco de dados relacional e armazenamento de arquivos.

A entrega não depende de uma implantação real no Azure.

## Documentação

Durante o desenvolvimento serão adicionados:

* diagrama de domínio;
* modelo de dados;
* instruções de migração;
* funcionamento do pagamento simulado;
* justificativas dos serviços Microsoft Azure;
* atendimento aos itens da rubrica.

## Autor

Thiago Oliveira
