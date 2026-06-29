# Diagrama de Domínio — Plataforma Musical

## 1. Objetivo

Este documento apresenta as principais entidades, atributos, enumerações e relacionamentos do domínio da Plataforma Musical.

O modelo representa as funcionalidades implementadas para:

* cadastro e autenticação de usuários;
* catálogo de bandas, álbuns e músicas;
* planos e assinaturas;
* transações simuladas;
* músicas e bandas favoritas;
* listas de reprodução.

## 2. Diagrama

```mermaid
classDiagram
    class Usuario {
        +int Id
        +string Nome
        +string Email
        +string SenhaHash
        +DateTime DataCriacao
    }

    class Plano {
        +int Id
        +string Nome
        +string Descricao
        +decimal Valor
        +bool EstaAtivo
    }

    class Assinatura {
        +int Id
        +int UsuarioId
        +int PlanoId
        +SituacaoAssinatura Situacao
        +DateTime DataInicio
        +DateTime? DataEncerramento
        +Ativar()
        +Inativar()
        +Encerrar()
    }

    class Transacao {
        +int Id
        +int UsuarioId
        +int PlanoId
        +decimal Valor
        +SituacaoTransacao Situacao
        +string Mensagem
        +string? CodigoAutorizacao
        +DateTime DataHora
        +CriarAprovada()
        +CriarNegada()
    }

    class Banda {
        +int Id
        +string Nome
        +string Descricao
        +string CaminhoImagem
    }

    class Album {
        +int Id
        +int BandaId
        +string Titulo
        +int AnoLancamento
        +string CaminhoCapa
    }

    class Musica {
        +int Id
        +int AlbumId
        +string Titulo
        +int DuracaoEmSegundos
        +string CaminhoArquivo
    }

    class MusicaFavorita {
        +int UsuarioId
        +int MusicaId
        +DateTime DataFavoritacao
    }

    class BandaFavorita {
        +int UsuarioId
        +int BandaId
        +DateTime DataFavoritacao
    }

    class ListaReproducao {
        +int Id
        +int UsuarioId
        +string Nome
        +string? Descricao
        +DateTime DataCriacao
    }

    class ItemListaReproducao {
        +int ListaReproducaoId
        +int MusicaId
        +DateTime DataAdicao
    }

    class SituacaoAssinatura {
        <<enumeration>>
        Ativa
        Inativa
        Encerrada
    }

    class SituacaoTransacao {
        <<enumeration>>
        Aprovada
        Negada
    }

    Usuario "1" --> "0..*" Assinatura : possui
    Plano "1" --> "0..*" Assinatura : corresponde

    Usuario "1" --> "0..*" Transacao : realiza
    Plano "1" --> "0..*" Transacao : relacionado

    Banda "1" --> "0..*" Album : possui
    Album "1" --> "0..*" Musica : possui

    Usuario "1" --> "0..*" MusicaFavorita : registra
    Musica "1" --> "0..*" MusicaFavorita : recebe

    Usuario "1" --> "0..*" BandaFavorita : registra
    Banda "1" --> "0..*" BandaFavorita : recebe

    Usuario "1" --> "0..*" ListaReproducao : cria
    ListaReproducao "1" --> "0..*" ItemListaReproducao : contém
    Musica "1" --> "0..*" ItemListaReproducao : participa

    Assinatura --> SituacaoAssinatura
    Transacao --> SituacaoTransacao
```

## 3. Entidades e relacionamentos

### 3.1 Usuário

A entidade `Usuario` representa uma pessoa cadastrada na plataforma.

Ela armazena:

* identificador;
* nome;
* endereço de e-mail;
* hash da senha;
* data de criação.

O endereço de e-mail é normalizado para letras minúsculas e possui restrição de unicidade no banco de dados.

A senha não é armazenada em texto puro.

Um usuário pode possuir:

* várias assinaturas ao longo do tempo;
* várias transações;
* várias músicas favoritas;
* várias bandas favoritas;
* várias listas de reprodução.

Implementação:

```text
PlataformaMusical.Dominio/Entidades/Usuario.cs
```

Configuração do Entity Framework:

```text
PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDoUsuario.cs
```

### 3.2 Plano

A entidade `Plano` representa uma opção de assinatura oferecida pela plataforma.

Cada plano possui:

* nome;
* descrição;
* valor;
* indicação de disponibilidade.

Somente planos ativos podem ser contratados.

Um plano pode estar relacionado a várias assinaturas e várias transações.

Implementação:

```text
PlataformaMusical.Dominio/Entidades/Plano.cs
```

Configuração do Entity Framework:

```text
PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDoPlano.cs
```

### 3.3 Assinatura

A entidade `Assinatura` relaciona um usuário a um plano contratado.

Os estados possíveis são:

```text
Ativa
Inativa
Encerrada
```

Uma nova assinatura é criada inicialmente como ativa.

Quando o usuário troca de plano após uma transação aprovada:

1. a assinatura ativa anterior é encerrada;
2. sua data de encerramento é preenchida;
3. uma nova assinatura ativa é criada para o plano escolhido.

O sistema consulta a assinatura ativa do usuário antes de iniciar uma nova contratação.

A tentativa de contratar novamente o mesmo plano ativo é bloqueada pela camada de aplicação.

A regra de somente uma assinatura ativa por usuário é controlada pelo serviço de contratação e pela consulta da assinatura atual.

Implementação:

```text
PlataformaMusical.Dominio/Entidades/Assinatura.cs
PlataformaMusical.Dominio/Enumeracoes/SituacaoAssinatura.cs
```

Serviço responsável pela contratação e troca de plano:

```text
PlataformaMusical.Aplicacao/Servicos/ServicoDeContratacaoDePlano.cs
Classe: ServicoDeContratacaoDePlano
Métodos: ContratarAsync e RegistrarAprovacaoAsync
```

Configuração do Entity Framework:

```text
PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDaAssinatura.cs
```

### 3.4 Transação

A entidade `Transacao` representa uma tentativa de contratação de plano.

Cada transação registra:

* usuário;
* plano;
* valor;
* situação;
* mensagem;
* código de autorização, quando aplicável;
* data e hora.

Os estados possíveis são:

```text
Aprovada
Negada
```

Uma transação aprovada exige um código de autorização.

O código simulado é gerado no formato:

```text
SIM-IDENTIFICADOR
```

Uma transação negada não possui código de autorização.

Tanto as transações aprovadas quanto as negadas permanecem registradas no histórico do usuário.

Implementação:

```text
PlataformaMusical.Dominio/Entidades/Transacao.cs
PlataformaMusical.Dominio/Enumeracoes/SituacaoTransacao.cs
```

Criação das transações:

```text
PlataformaMusical.Aplicacao/Servicos/ServicoDeContratacaoDePlano.cs
Métodos: RegistrarAprovacaoAsync, RegistrarNegacaoAsync e GerarCodigoDeAutorizacao
```

Configuração do Entity Framework:

```text
PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDaTransacao.cs
```

### 3.5 Gateway de autorização simulado

O gateway de autorização não é uma entidade persistida. Ele representa uma integração simulada utilizada pela camada de aplicação.

A transação é negada quando o nome do usuário contém a palavra:

```text
Negado
```

A comparação não diferencia letras maiúsculas de minúsculas.

Nos demais casos, a autorização é aprovada.

Implementação da interface:

```text
PlataformaMusical.Aplicacao/Interfaces/Transacoes/IGatewayDeAutorizacaoDeTransacao.cs
```

Implementação simulada:

```text
PlataformaMusical.Infraestrutura/Integracoes/Transacoes/GatewayDeAutorizacaoDeTransacaoSimulado.cs
```

### 3.6 Catálogo musical

O catálogo possui três entidades principais:

```text
Banda
Album
Musica
```

Uma banda pode possuir vários álbuns.

Cada álbum pertence a uma única banda.

Um álbum pode possuir várias músicas.

Cada música pertence a um único álbum.

Implementações:

```text
PlataformaMusical.Dominio/Entidades/Banda.cs
PlataformaMusical.Dominio/Entidades/Album.cs
PlataformaMusical.Dominio/Entidades/Musica.cs
```

Configurações do Entity Framework:

```text
PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDaBanda.cs
PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDoAlbum.cs
PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDaMusica.cs
```

Os campos utilizados na busca possuem índices apropriados, principalmente:

* nome da banda;
* título da música;
* banda e título do álbum;
* álbum e título da música.

### 3.7 Músicas favoritas

A entidade `MusicaFavorita` representa a associação entre um usuário e uma música.

Sua chave primária composta utiliza:

```text
UsuarioId
MusicaId
```

Essa chave impede que o mesmo usuário favorite a mesma música mais de uma vez.

A remoção do favorito exclui somente o registro associativo. A música continua no catálogo.

Implementação:

```text
PlataformaMusical.Dominio/Entidades/MusicaFavorita.cs
```

Configuração do Entity Framework:

```text
PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDaMusicaFavorita.cs
```

### 3.8 Bandas favoritas

A entidade `BandaFavorita` representa a associação entre um usuário e uma banda.

Sua chave primária composta utiliza:

```text
UsuarioId
BandaId
```

Essa chave impede que o mesmo usuário favorite a mesma banda mais de uma vez.

A remoção do favorito não exclui a banda do catálogo.

Implementação:

```text
PlataformaMusical.Dominio/Entidades/BandaFavorita.cs
```

Configuração do Entity Framework:

```text
PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDaBandaFavorita.cs
```

### 3.9 Listas de reprodução

A entidade `ListaReproducao` representa uma lista criada por um usuário.

Cada lista possui:

* identificador;
* usuário proprietário;
* nome;
* descrição opcional;
* data de criação.

Um usuário pode criar várias listas.

A interface permite:

* criar listas;
* consultar as listas do usuário;
* abrir os detalhes de uma lista;
* adicionar músicas;
* remover músicas.

A exclusão de listas não faz parte das funcionalidades disponibilizadas na interface.

Implementação:

```text
PlataformaMusical.Dominio/Entidades/ListaReproducao.cs
```

Configuração do Entity Framework:

```text
PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDaListaReproducao.cs
```

### 3.10 Itens das listas de reprodução

A entidade `ItemListaReproducao` representa a associação entre uma lista e uma música.

Sua chave primária composta utiliza:

```text
ListaReproducaoId
MusicaId
```

Essa chave impede que a mesma música seja adicionada duas vezes à mesma lista.

Uma música pode estar presente em várias listas diferentes.

Implementação:

```text
PlataformaMusical.Dominio/Entidades/ItemListaReproducao.cs
```

Configuração do Entity Framework:

```text
PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDoItemListaReproducao.cs
```

## 4. Comportamentos de exclusão

As relações entre usuários e seus dados utilizam:

```text
DeleteBehavior.Restrict
```

Esse comportamento impede a exclusão de um usuário enquanto existirem registros relacionados, como:

* assinaturas;
* transações;
* favoritos;
* listas de reprodução.

As relações de assinatura e transação com o plano também utilizam `Restrict`.

A relação entre uma lista de reprodução e seus itens utiliza:

```text
DeleteBehavior.Cascade
```

Portanto, caso uma lista seja removida diretamente pela camada de dados, seus itens associados também são removidos.

A relação entre `ItemListaReproducao` e `Musica` utiliza:

```text
DeleteBehavior.Restrict
```

Assim, a remoção dos itens ou da lista não exclui as músicas do catálogo.

Configurações relevantes:

```text
PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDaAssinatura.cs
PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDaTransacao.cs
PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDaListaReproducao.cs
PlataformaMusical.Infraestrutura/Dados/Configuracoes/ConfiguracaoDoItemListaReproducao.cs
```

## 5. Persistência da contratação

Em uma transação negada:

1. uma entidade `Transacao` com situação `Negada` é criada;
2. a transação é adicionada ao repositório;
3. as alterações são persistidas;
4. nenhuma assinatura é criada ou modificada.

Em uma transação aprovada:

1. um código de autorização é gerado;
2. uma transação com situação `Aprovada` é criada;
3. a assinatura ativa anterior, quando existente, é encerrada;
4. uma nova assinatura ativa é criada;
5. a transação e a assinatura são adicionadas aos repositórios;
6. todas as alterações são persistidas por uma única unidade de trabalho.

Implementação:

```text
PlataformaMusical.Aplicacao/Servicos/ServicoDeContratacaoDePlano.cs
Classe: ServicoDeContratacaoDePlano
Métodos: RegistrarNegacaoAsync e RegistrarAprovacaoAsync
```

Unidade de trabalho:

```text
PlataformaMusical.Dominio/Interfaces/IUnidadeDeTrabalho.cs
PlataformaMusical.Infraestrutura/Dados/ContextoPlataformaMusical.cs
```

## 6. Arquivos de mídia

Os arquivos de áudio, capas e imagens não são armazenados como conteúdo binário no SQL Server.

O banco mantém somente seus caminhos relativos.

Na execução local, os arquivos ficam no projeto da Web API:

```text
PlataformaMusical.Api/wwwroot/midias
```

A entidade `Musica` armazena o caminho do arquivo de áudio.

As entidades `Album` e `Banda` armazenam os caminhos das capas e imagens.
