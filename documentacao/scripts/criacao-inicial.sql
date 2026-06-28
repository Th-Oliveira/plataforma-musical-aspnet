IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Bandas] (
    [Id] int NOT NULL IDENTITY,
    [Nome] nvarchar(150) NOT NULL,
    [Descricao] nvarchar(1000) NOT NULL,
    [CaminhoImagem] nvarchar(500) NOT NULL,
    CONSTRAINT [PK_Bandas] PRIMARY KEY ([Id])
);

CREATE TABLE [Planos] (
    [Id] int NOT NULL IDENTITY,
    [Nome] nvarchar(80) NOT NULL,
    [Descricao] nvarchar(500) NOT NULL,
    [Valor] decimal(10,2) NOT NULL,
    [EstaAtivo] bit NOT NULL,
    CONSTRAINT [PK_Planos] PRIMARY KEY ([Id])
);

CREATE TABLE [Usuarios] (
    [Id] int NOT NULL IDENTITY,
    [Nome] nvarchar(120) NOT NULL,
    [Email] nvarchar(180) NOT NULL,
    [SenhaHash] nvarchar(500) NOT NULL,
    [DataCriacao] datetime2 NOT NULL,
    CONSTRAINT [PK_Usuarios] PRIMARY KEY ([Id])
);

CREATE TABLE [Albuns] (
    [Id] int NOT NULL IDENTITY,
    [BandaId] int NOT NULL,
    [Titulo] nvarchar(200) NOT NULL,
    [AnoLancamento] int NOT NULL,
    [CaminhoCapa] nvarchar(500) NOT NULL,
    CONSTRAINT [PK_Albuns] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Albuns_Bandas_BandaId] FOREIGN KEY ([BandaId]) REFERENCES [Bandas] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Assinaturas] (
    [Id] int NOT NULL IDENTITY,
    [UsuarioId] int NOT NULL,
    [PlanoId] int NOT NULL,
    [Situacao] int NOT NULL,
    [DataInicio] datetime2 NOT NULL,
    [DataEncerramento] datetime2 NULL,
    CONSTRAINT [PK_Assinaturas] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Assinaturas_Planos_PlanoId] FOREIGN KEY ([PlanoId]) REFERENCES [Planos] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Assinaturas_Usuarios_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [BandasFavoritas] (
    [UsuarioId] int NOT NULL,
    [BandaId] int NOT NULL,
    [DataFavoritacao] datetime2 NOT NULL,
    CONSTRAINT [PK_BandasFavoritas] PRIMARY KEY ([UsuarioId], [BandaId]),
    CONSTRAINT [FK_BandasFavoritas_Bandas_BandaId] FOREIGN KEY ([BandaId]) REFERENCES [Bandas] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_BandasFavoritas_Usuarios_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ListasReproducao] (
    [Id] int NOT NULL IDENTITY,
    [UsuarioId] int NOT NULL,
    [Nome] nvarchar(120) NOT NULL,
    [Descricao] nvarchar(500) NULL,
    [DataCriacao] datetime2 NOT NULL,
    CONSTRAINT [PK_ListasReproducao] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ListasReproducao_Usuarios_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Transacoes] (
    [Id] int NOT NULL IDENTITY,
    [UsuarioId] int NOT NULL,
    [PlanoId] int NOT NULL,
    [Valor] decimal(10,2) NOT NULL,
    [Situacao] int NOT NULL,
    [Mensagem] nvarchar(500) NOT NULL,
    [CodigoAutorizacao] nvarchar(100) NULL,
    [DataHora] datetime2 NOT NULL,
    CONSTRAINT [PK_Transacoes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Transacoes_Planos_PlanoId] FOREIGN KEY ([PlanoId]) REFERENCES [Planos] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Transacoes_Usuarios_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Musicas] (
    [Id] int NOT NULL IDENTITY,
    [AlbumId] int NOT NULL,
    [Titulo] nvarchar(200) NOT NULL,
    [DuracaoEmSegundos] int NOT NULL,
    [CaminhoArquivo] nvarchar(500) NOT NULL,
    CONSTRAINT [PK_Musicas] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Musicas_Albuns_AlbumId] FOREIGN KEY ([AlbumId]) REFERENCES [Albuns] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ItensListaReproducao] (
    [ListaReproducaoId] int NOT NULL,
    [MusicaId] int NOT NULL,
    [DataAdicao] datetime2 NOT NULL,
    CONSTRAINT [PK_ItensListaReproducao] PRIMARY KEY ([ListaReproducaoId], [MusicaId]),
    CONSTRAINT [FK_ItensListaReproducao_ListasReproducao_ListaReproducaoId] FOREIGN KEY ([ListaReproducaoId]) REFERENCES [ListasReproducao] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_ItensListaReproducao_Musicas_MusicaId] FOREIGN KEY ([MusicaId]) REFERENCES [Musicas] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [MusicasFavoritas] (
    [UsuarioId] int NOT NULL,
    [MusicaId] int NOT NULL,
    [DataFavoritacao] datetime2 NOT NULL,
    CONSTRAINT [PK_MusicasFavoritas] PRIMARY KEY ([UsuarioId], [MusicaId]),
    CONSTRAINT [FK_MusicasFavoritas_Musicas_MusicaId] FOREIGN KEY ([MusicaId]) REFERENCES [Musicas] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MusicasFavoritas_Usuarios_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_Albuns_BandaId] ON [Albuns] ([BandaId]);

CREATE INDEX [IX_Albuns_BandaId_Titulo] ON [Albuns] ([BandaId], [Titulo]);

CREATE INDEX [IX_Assinaturas_PlanoId] ON [Assinaturas] ([PlanoId]);

CREATE INDEX [IX_Assinaturas_UsuarioId_Situacao] ON [Assinaturas] ([UsuarioId], [Situacao]);

CREATE INDEX [IX_Bandas_Nome] ON [Bandas] ([Nome]);

CREATE INDEX [IX_BandasFavoritas_BandaId] ON [BandasFavoritas] ([BandaId]);

CREATE INDEX [IX_BandasFavoritas_UsuarioId_DataFavoritacao] ON [BandasFavoritas] ([UsuarioId], [DataFavoritacao]);

CREATE INDEX [IX_ItensListaReproducao_ListaId_DataAdicao] ON [ItensListaReproducao] ([ListaReproducaoId], [DataAdicao]);

CREATE INDEX [IX_ItensListaReproducao_MusicaId] ON [ItensListaReproducao] ([MusicaId]);

CREATE INDEX [IX_ListasReproducao_UsuarioId] ON [ListasReproducao] ([UsuarioId]);

CREATE INDEX [IX_ListasReproducao_UsuarioId_DataCriacao] ON [ListasReproducao] ([UsuarioId], [DataCriacao]);

CREATE INDEX [IX_Musicas_AlbumId] ON [Musicas] ([AlbumId]);

CREATE INDEX [IX_Musicas_AlbumId_Titulo] ON [Musicas] ([AlbumId], [Titulo]);

CREATE INDEX [IX_Musicas_Titulo] ON [Musicas] ([Titulo]);

CREATE INDEX [IX_MusicasFavoritas_MusicaId] ON [MusicasFavoritas] ([MusicaId]);

CREATE INDEX [IX_MusicasFavoritas_UsuarioId_DataFavoritacao] ON [MusicasFavoritas] ([UsuarioId], [DataFavoritacao]);

CREATE INDEX [IX_Planos_EstaAtivo] ON [Planos] ([EstaAtivo]);

CREATE INDEX [IX_Transacoes_PlanoId] ON [Transacoes] ([PlanoId]);

CREATE INDEX [IX_Transacoes_UsuarioId_DataHora] ON [Transacoes] ([UsuarioId], [DataHora]);

CREATE UNIQUE INDEX [IX_Usuarios_Email] ON [Usuarios] ([Email]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260628050951_CriacaoInicial', N'9.0.17');

COMMIT;
GO

