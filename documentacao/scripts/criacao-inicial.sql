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
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE TABLE [Bandas] (
        [Id] int NOT NULL IDENTITY,
        [Nome] nvarchar(150) NOT NULL,
        [Descricao] nvarchar(1000) NOT NULL,
        [CaminhoImagem] nvarchar(500) NOT NULL,
        CONSTRAINT [PK_Bandas] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE TABLE [Planos] (
        [Id] int NOT NULL IDENTITY,
        [Nome] nvarchar(80) NOT NULL,
        [Descricao] nvarchar(500) NOT NULL,
        [Valor] decimal(10,2) NOT NULL,
        [EstaAtivo] bit NOT NULL,
        CONSTRAINT [PK_Planos] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE TABLE [Usuarios] (
        [Id] int NOT NULL IDENTITY,
        [Nome] nvarchar(120) NOT NULL,
        [Email] nvarchar(180) NOT NULL,
        [SenhaHash] nvarchar(500) NOT NULL,
        [DataCriacao] datetime2 NOT NULL,
        CONSTRAINT [PK_Usuarios] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE TABLE [Albuns] (
        [Id] int NOT NULL IDENTITY,
        [BandaId] int NOT NULL,
        [Titulo] nvarchar(200) NOT NULL,
        [AnoLancamento] int NOT NULL,
        [CaminhoCapa] nvarchar(500) NOT NULL,
        CONSTRAINT [PK_Albuns] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Albuns_Bandas_BandaId] FOREIGN KEY ([BandaId]) REFERENCES [Bandas] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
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
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE TABLE [BandasFavoritas] (
        [UsuarioId] int NOT NULL,
        [BandaId] int NOT NULL,
        [DataFavoritacao] datetime2 NOT NULL,
        CONSTRAINT [PK_BandasFavoritas] PRIMARY KEY ([UsuarioId], [BandaId]),
        CONSTRAINT [FK_BandasFavoritas_Bandas_BandaId] FOREIGN KEY ([BandaId]) REFERENCES [Bandas] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_BandasFavoritas_Usuarios_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE TABLE [ListasReproducao] (
        [Id] int NOT NULL IDENTITY,
        [UsuarioId] int NOT NULL,
        [Nome] nvarchar(120) NOT NULL,
        [Descricao] nvarchar(500) NULL,
        [DataCriacao] datetime2 NOT NULL,
        CONSTRAINT [PK_ListasReproducao] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ListasReproducao_Usuarios_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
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
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE TABLE [Musicas] (
        [Id] int NOT NULL IDENTITY,
        [AlbumId] int NOT NULL,
        [Titulo] nvarchar(200) NOT NULL,
        [DuracaoEmSegundos] int NOT NULL,
        [CaminhoArquivo] nvarchar(500) NOT NULL,
        CONSTRAINT [PK_Musicas] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Musicas_Albuns_AlbumId] FOREIGN KEY ([AlbumId]) REFERENCES [Albuns] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE TABLE [ItensListaReproducao] (
        [ListaReproducaoId] int NOT NULL,
        [MusicaId] int NOT NULL,
        [DataAdicao] datetime2 NOT NULL,
        CONSTRAINT [PK_ItensListaReproducao] PRIMARY KEY ([ListaReproducaoId], [MusicaId]),
        CONSTRAINT [FK_ItensListaReproducao_ListasReproducao_ListaReproducaoId] FOREIGN KEY ([ListaReproducaoId]) REFERENCES [ListasReproducao] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_ItensListaReproducao_Musicas_MusicaId] FOREIGN KEY ([MusicaId]) REFERENCES [Musicas] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE TABLE [MusicasFavoritas] (
        [UsuarioId] int NOT NULL,
        [MusicaId] int NOT NULL,
        [DataFavoritacao] datetime2 NOT NULL,
        CONSTRAINT [PK_MusicasFavoritas] PRIMARY KEY ([UsuarioId], [MusicaId]),
        CONSTRAINT [FK_MusicasFavoritas_Musicas_MusicaId] FOREIGN KEY ([MusicaId]) REFERENCES [Musicas] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_MusicasFavoritas_Usuarios_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_Albuns_BandaId] ON [Albuns] ([BandaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_Albuns_BandaId_Titulo] ON [Albuns] ([BandaId], [Titulo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_Assinaturas_PlanoId] ON [Assinaturas] ([PlanoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_Assinaturas_UsuarioId_Situacao] ON [Assinaturas] ([UsuarioId], [Situacao]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_Bandas_Nome] ON [Bandas] ([Nome]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_BandasFavoritas_BandaId] ON [BandasFavoritas] ([BandaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_BandasFavoritas_UsuarioId_DataFavoritacao] ON [BandasFavoritas] ([UsuarioId], [DataFavoritacao]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_ItensListaReproducao_ListaId_DataAdicao] ON [ItensListaReproducao] ([ListaReproducaoId], [DataAdicao]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_ItensListaReproducao_MusicaId] ON [ItensListaReproducao] ([MusicaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_ListasReproducao_UsuarioId] ON [ListasReproducao] ([UsuarioId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_ListasReproducao_UsuarioId_DataCriacao] ON [ListasReproducao] ([UsuarioId], [DataCriacao]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_Musicas_AlbumId] ON [Musicas] ([AlbumId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_Musicas_AlbumId_Titulo] ON [Musicas] ([AlbumId], [Titulo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_Musicas_Titulo] ON [Musicas] ([Titulo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_MusicasFavoritas_MusicaId] ON [MusicasFavoritas] ([MusicaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_MusicasFavoritas_UsuarioId_DataFavoritacao] ON [MusicasFavoritas] ([UsuarioId], [DataFavoritacao]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_Planos_EstaAtivo] ON [Planos] ([EstaAtivo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_Transacoes_PlanoId] ON [Transacoes] ([PlanoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_Transacoes_UsuarioId_DataHora] ON [Transacoes] ([UsuarioId], [DataHora]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Usuarios_Email] ON [Usuarios] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628050951_CriacaoInicial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260628050951_CriacaoInicial', N'9.0.17');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628061318_AdicionaCargaInicial'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CaminhoImagem', N'Descricao', N'Nome') AND [object_id] = OBJECT_ID(N'[Bandas]'))
        SET IDENTITY_INSERT [Bandas] ON;
    EXEC(N'INSERT INTO [Bandas] ([Id], [CaminhoImagem], [Descricao], [Nome])
    VALUES (1, N''/midias/imagens/bandas/aurora-urbana.svg'', N''Banda de pop alternativo inspirada no cotidiano das grandes cidades.'', N''Aurora Urbana''),
    (2, N''/midias/imagens/bandas/horizonte-azul.svg'', N''Grupo instrumental com composições inspiradas no mar e em paisagens naturais.'', N''Horizonte Azul''),
    (3, N''/midias/imagens/bandas/circuito-lunar.svg'', N''Banda de música eletrônica com sonoridade espacial e experimental.'', N''Circuito Lunar'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CaminhoImagem', N'Descricao', N'Nome') AND [object_id] = OBJECT_ID(N'[Bandas]'))
        SET IDENTITY_INSERT [Bandas] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628061318_AdicionaCargaInicial'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Descricao', N'EstaAtivo', N'Nome', N'Valor') AND [object_id] = OBJECT_ID(N'[Planos]'))
        SET IDENTITY_INSERT [Planos] ON;
    EXEC(N'INSERT INTO [Planos] ([Id], [Descricao], [EstaAtivo], [Nome], [Valor])
    VALUES (1, N''Plano individual com acesso ao catálogo musical e criação de listas de reprodução.'', CAST(1 AS bit), N''Básico'', 9.9),
    (2, N''Plano com acesso completo ao catálogo, favoritos e listas de reprodução personalizadas.'', CAST(1 AS bit), N''Premium'', 19.9),
    (3, N''Plano destinado ao uso familiar, com acesso completo às funcionalidades da plataforma.'', CAST(1 AS bit), N''Família'', 29.9)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Descricao', N'EstaAtivo', N'Nome', N'Valor') AND [object_id] = OBJECT_ID(N'[Planos]'))
        SET IDENTITY_INSERT [Planos] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628061318_AdicionaCargaInicial'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AnoLancamento', N'BandaId', N'CaminhoCapa', N'Titulo') AND [object_id] = OBJECT_ID(N'[Albuns]'))
        SET IDENTITY_INSERT [Albuns] ON;
    EXEC(N'INSERT INTO [Albuns] ([Id], [AnoLancamento], [BandaId], [CaminhoCapa], [Titulo])
    VALUES (1, 2024, 1, N''/midias/imagens/albuns/luzes-da-cidade.svg'', N''Luzes da Cidade''),
    (2, 2025, 1, N''/midias/imagens/albuns/entre-ruas.svg'', N''Entre Ruas''),
    (3, 2023, 2, N''/midias/imagens/albuns/mar-aberto.svg'', N''Mar Aberto''),
    (4, 2025, 3, N''/midias/imagens/albuns/orbita.svg'', N''Órbita'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AnoLancamento', N'BandaId', N'CaminhoCapa', N'Titulo') AND [object_id] = OBJECT_ID(N'[Albuns]'))
        SET IDENTITY_INSERT [Albuns] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628061318_AdicionaCargaInicial'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AlbumId', N'CaminhoArquivo', N'DuracaoEmSegundos', N'Titulo') AND [object_id] = OBJECT_ID(N'[Musicas]'))
        SET IDENTITY_INSERT [Musicas] ON;
    EXEC(N'INSERT INTO [Musicas] ([Id], [AlbumId], [CaminhoArquivo], [DuracaoEmSegundos], [Titulo])
    VALUES (1, 1, N''/midias/musicas/primeira-luz.wav'', 192, N''Primeira Luz''),
    (2, 1, N''/midias/musicas/cidade-acordada.wav'', 215, N''Cidade Acordada''),
    (3, 2, N''/midias/musicas/passos-no-asfalto.wav'', 204, N''Passos no Asfalto''),
    (4, 2, N''/midias/musicas/ultimo-trem.wav'', 228, N''Último Trem''),
    (5, 3, N''/midias/musicas/horizonte-distante.wav'', 210, N''Horizonte Distante''),
    (6, 3, N''/midias/musicas/vento-do-norte.wav'', 198, N''Vento do Norte''),
    (7, 4, N''/midias/musicas/gravidade-zero.wav'', 222, N''Gravidade Zero''),
    (8, 4, N''/midias/musicas/sinais-da-lua.wav'', 206, N''Sinais da Lua'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AlbumId', N'CaminhoArquivo', N'DuracaoEmSegundos', N'Titulo') AND [object_id] = OBJECT_ID(N'[Musicas]'))
        SET IDENTITY_INSERT [Musicas] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628061318_AdicionaCargaInicial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260628061318_AdicionaCargaInicial', N'9.0.17');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260629065615_AdicionaUsuarioDemonstracao'
)
BEGIN
    IF NOT EXISTS
    (
        SELECT 1
        FROM [Usuarios]
        WHERE [Email] =
            N'usuario.demo@plataformamusical.local'
    )
    BEGIN
        INSERT INTO [Usuarios]
        (
            [Nome],
            [Email],
            [SenhaHash],
            [DataCriacao]
        )
        VALUES
        (
            N'Usuario Demonstracao',
            N'usuario.demo@plataformamusical.local',
            N'AQAAAAIAAYagAAAAEKpgDpvXRFKXxiy9g20A0ZbsEiYmtdounkJ3DIi/MiNO1T1hUwtmv+Yvxb1oZLVt0Q==',
            SYSUTCDATETIME()
        );
    END;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260629065615_AdicionaUsuarioDemonstracao'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260629065615_AdicionaUsuarioDemonstracao', N'9.0.17');
END;

COMMIT;
GO

