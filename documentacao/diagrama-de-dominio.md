# Diagrama de Domínio — Plataforma Musical

## 1. Objetivo

Este documento representa as principais entidades, atributos e relacionamentos do domínio da Plataforma Musical.

O modelo foi elaborado a partir dos casos de uso e das regras de negócio definidas para cadastro, autenticação, catálogo musical, assinaturas, pagamentos, favoritos e listas de reprodução.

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
        +DateTime? DataInicio
        +DateTime? DataEncerramento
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
        Pendente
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
    Plano "1" --> "0..*" Assinatura : contratado em

    Usuario "1" --> "0..*" Transacao : realiza
    Plano "1" --> "0..*" Transacao : relacionado a

    Banda "1" --> "0..*" Album : possui
    Album "1" --> "0..*" Musica : possui

    Usuario "1" --> "0..*" MusicaFavorita : registra
    Musica "1" --> "0..*" MusicaFavorita : recebe

    Usuario "1" --> "0..*" BandaFavorita : registra
    Banda "1" --> "0..*" BandaFavorita : recebe

    Usuario "1" --> "0..*" ListaReproducao : cria
    ListaReproducao "1" --> "0..*" ItemListaReproducao : contem
    Musica "1" --> "0..*" ItemListaReproducao : adicionada em

    Assinatura --> SituacaoAssinatura
    Transacao --> SituacaoTransacao
```

## 3. Relacionamentos

### 3.1 Usuário e assinatura

Um usuário poderá possuir várias assinaturas ao longo do tempo, mas somente uma poderá estar ativa.

A assinatura será criada somente quando o gateway de pagamento simulado aprovar a transação.

Quando uma nova assinatura for aprovada, uma eventual assinatura ativa anterior será encerrada e a nova assinatura passará a representar o plano atual do usuário.

Cada assinatura estará relacionada a um único usuário e a um único plano.


### 3.2 Plano e assinatura

Um plano poderá ser contratado por vários usuários.

Uma assinatura deverá estar vinculada a apenas um plano.

### 3.3 Transações

Uma transação representará uma tentativa de pagamento de um plano.

Cada transação estará relacionada:

* a um usuário;
* a um plano;
* ao valor enviado para autorização;
* ao resultado devolvido pelo gateway simulado.

As transações aprovadas e negadas permanecerão registradas.

### 3.4 Catálogo musical

Uma banda poderá possuir vários álbuns.

Cada álbum pertencerá a uma única banda e poderá possuir várias músicas.

Cada música pertencerá a apenas um álbum.

### 3.5 Músicas favoritas

O relacionamento entre usuários e músicas será representado pela entidade `MusicaFavorita`.

A chave composta será formada por:

* `UsuarioId`;
* `MusicaId`.

Essa configuração impedirá que o mesmo usuário favorite a mesma música mais de uma vez.

### 3.6 Bandas favoritas

O relacionamento entre usuários e bandas será representado pela entidade `BandaFavorita`.

A chave composta será formada por:

* `UsuarioId`;
* `BandaId`.

Essa configuração impedirá que o mesmo usuário favorite a mesma banda mais de uma vez.

### 3.7 Listas de reprodução

Um usuário poderá criar várias listas de reprodução.

Cada lista pertencerá a somente um usuário.

A associação entre listas e músicas será representada pela entidade `ItemListaReproducao`.

A chave composta será formada por:

* `ListaReproducaoId`;
* `MusicaId`.

Essa configuração impedirá que uma música apareça duas vezes na mesma lista.

## 4. Observações técnicas

1. Os identificadores das entidades principais serão números inteiros gerados pelo banco de dados.
2. As entidades associativas utilizarão chaves compostas.
3. O arquivo MP3 não será armazenado no banco de dados.
4. A entidade `Musica` armazenará somente o caminho relativo do arquivo.
5. As capas e imagens também serão representadas por seus caminhos.
6. A senha do usuário não deverá ser armazenada em texto puro.
7. As enumerações representarão situações controladas pelo domínio.
8. Os relacionamentos serão configurados posteriormente com o Entity Framework Core.
9. As restrições de unicidade serão configuradas tanto no domínio quanto no banco de dados.
10. O gateway de pagamento simulado não aparece como entidade porque representa um serviço da aplicação, e não um dado persistido no domínio.

## 5. Decisões finais do modelo

### 5.1 Assinatura e transação

A entidade `Transacao` estará diretamente relacionada ao usuário e ao plano porque representa uma tentativa de contratação, independentemente de o pagamento ser aprovado ou negado.

Uma assinatura será criada somente após uma transação aprovada.

Uma transação negada permanecerá registrada, mas não produzirá uma assinatura.

### 5.2 Unicidade dos usuários

O endereço de e-mail deverá possuir uma restrição de unicidade no banco de dados.

A aplicação também verificará a existência do e-mail antes de cadastrar um novo usuário.

### 5.3 Índices para pesquisa

Serão criados índices para os campos utilizados com frequência na pesquisa:

* nome da banda;
* título da música.

Esses índices apoiarão o requisito de desempenho da busca.

### 5.4 Favoritos

As entidades `MusicaFavorita` e `BandaFavorita` utilizarão chaves compostas.

Essas chaves impedirão que um usuário favorite o mesmo conteúdo mais de uma vez.

### 5.5 Listas de reprodução

A entidade `ItemListaReproducao` utilizará uma chave composta formada pelo identificador da lista e pelo identificador da música.

Essa chave impedirá que uma música seja adicionada duas vezes à mesma lista.

### 5.6 Arquivos de mídia

O conteúdo dos arquivos de música e das imagens não será armazenado no SQL Server.

Na execução local, os arquivos ficarão dentro do projeto da Web API, e o banco armazenará somente seus caminhos relativos.

Em uma arquitetura de implantação no Microsoft Azure, os arquivos poderiam ser transferidos para o Azure Blob Storage, mantendo no Azure SQL Database somente seus endereços ou identificadores.

### 5.7 Senha do usuário

A senha não será armazenada em texto puro.

Mesmo que o login seja simplificado, será armazenado somente o resultado de uma função de hash apropriada para senhas.

### 5.8 Gateway simulado

O gateway não será uma entidade persistida.

Ele será implementado como um serviço da camada de aplicação, acessado por meio de uma interface, para simular a aprovação ou a negação do pagamento.
