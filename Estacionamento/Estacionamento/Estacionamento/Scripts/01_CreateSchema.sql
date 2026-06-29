USE master;
GO

IF NOT EXISTS (
    SELECT name FROM sys.databases WHERE name = N'EstacionamentoDB'
)
BEGIN
    CREATE DATABASE EstacionamentoDB
        COLLATE Latin1_General_CI_AI;   
    PRINT '>> Banco EstacionamentoDB criado com sucesso.';
END
ELSE
    PRINT '>> Banco EstacionamentoDB já existe. Continuando...';
GO

USE EstacionamentoDB;
GO


IF NOT EXISTS (
    SELECT 1 FROM sys.objects
    WHERE object_id = OBJECT_ID(N'dbo.Veiculos') AND type = 'U'
)
BEGIN
    CREATE TABLE dbo.Veiculos
    (
        Id        INT           IDENTITY(1,1)  NOT NULL,
        Placa     VARCHAR(10)                  NOT NULL,
        Modelo    VARCHAR(100)                 NOT NULL,
        Cor       VARCHAR(50)                  NOT NULL,
        Tipo      TINYINT                      NOT NULL,   
        CriadoEm DATETIME                     NOT NULL  DEFAULT GETDATE(),

        CONSTRAINT PK_Veiculos      PRIMARY KEY (Id),
        CONSTRAINT UQ_Veiculos_Placa UNIQUE     (Placa),
        CONSTRAINT CK_Veiculos_Tipo  CHECK      (Tipo IN (0, 1, 2))
    );
    PRINT '>> Tabela dbo.Veiculos criada.';
END
ELSE
    PRINT '>> Tabela dbo.Veiculos já existe.';
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.objects
    WHERE object_id = OBJECT_ID(N'dbo.Tickets') AND type = 'U'
)
BEGIN
    CREATE TABLE dbo.Tickets
    (
        Id          INT            IDENTITY(1,1)  NOT NULL,
        Codigo      VARCHAR(20)                   NOT NULL,
        VeiculoId   INT                           NOT NULL,
        Vaga        VARCHAR(10)                   NOT NULL,
        HoraEntrada DATETIME                      NOT NULL  DEFAULT GETDATE(),
        HoraSaida   DATETIME                          NULL,
        ValorTotal  DECIMAL(10,2)                     NULL,
        Status      TINYINT                       NOT NULL  DEFAULT 0,  
        CriadoEm   DATETIME                      NOT NULL  DEFAULT GETDATE(),

        CONSTRAINT PK_Tickets         PRIMARY KEY (Id),
        CONSTRAINT UQ_Tickets_Codigo  UNIQUE      (Codigo),
        CONSTRAINT FK_Tickets_Veiculos FOREIGN KEY (VeiculoId)
            REFERENCES dbo.Veiculos (Id),
        CONSTRAINT CK_Tickets_Status  CHECK (Status IN (0, 1, 2)),
        CONSTRAINT CK_Tickets_Saida   CHECK (HoraSaida IS NULL OR HoraSaida >= HoraEntrada)
    );
    PRINT '>> Tabela dbo.Tickets criada.';
END
ELSE
    PRINT '>> Tabela dbo.Tickets já existe.';
GO


IF NOT EXISTS (
    SELECT 1 FROM sys.objects
    WHERE object_id = OBJECT_ID(N'dbo.Pagamentos') AND type = 'U'
)
BEGIN
    CREATE TABLE dbo.Pagamentos
    (
        Id             INT           IDENTITY(1,1)  NOT NULL,
        TicketId       INT                          NOT NULL,
        Valor          DECIMAL(10,2)                NOT NULL,
        Tipo           TINYINT                      NOT NULL,  
        DataHora       DATETIME                     NOT NULL  DEFAULT GETDATE(),
        Troco          DECIMAL(10,2)                    NULL,
        StatusAprovado BIT                          NOT NULL  DEFAULT 1,

        CONSTRAINT PK_Pagamentos          PRIMARY KEY (Id),
        CONSTRAINT FK_Pagamentos_Tickets  FOREIGN KEY (TicketId)
            REFERENCES dbo.Tickets (Id),
        CONSTRAINT CK_Pagamentos_Tipo     CHECK (Tipo IN (0, 1)),
        CONSTRAINT CK_Pagamentos_Valor    CHECK (Valor >= 0),
        CONSTRAINT CK_Pagamentos_Troco    CHECK (Troco IS NULL OR Troco >= 0)
    );
    PRINT '>> Tabela dbo.Pagamentos criada.';
END
ELSE
    PRINT '>> Tabela dbo.Pagamentos já existe.';
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Tickets_Status')
BEGIN
    CREATE NONCLUSTERED INDEX IX_Tickets_Status
        ON dbo.Tickets (Status)
        INCLUDE (VeiculoId, Vaga, HoraEntrada);
    PRINT '>> Índice IX_Tickets_Status criado.';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Tickets_VeiculoId')
BEGIN
    CREATE NONCLUSTERED INDEX IX_Tickets_VeiculoId
        ON dbo.Tickets (VeiculoId);
    PRINT '>> Índice IX_Tickets_VeiculoId criado.';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Pagamentos_TicketId')
BEGIN
    CREATE NONCLUSTERED INDEX IX_Pagamentos_TicketId
        ON dbo.Pagamentos (TicketId);
    PRINT '>> Índice IX_Pagamentos_TicketId criado.';
END
GO

PRINT '';
PRINT '======================================================';
PRINT ' VERIFICAÇÃO FINAL';
PRINT '======================================================';

SELECT
    t.name          AS Tabela,
    c.name          AS Coluna,
    tp.name         AS Tipo,
    c.max_length    AS Tamanho,
    c.is_nullable   AS Nulo,
    ISNULL(dc.definition, '') AS Padrao
FROM sys.tables    t
JOIN sys.columns   c  ON c.object_id  = t.object_id
JOIN sys.types     tp ON tp.user_type_id = c.user_type_id
LEFT JOIN sys.default_constraints dc
    ON dc.parent_object_id = c.object_id
    AND dc.parent_column_id = c.column_id
WHERE t.name IN ('Veiculos', 'Tickets', 'Pagamentos')
ORDER BY t.name, c.column_id;

PRINT '';
PRINT '>> Script finalizado com sucesso!';
PRINT '>> Banco: EstacionamentoDB';
PRINT '>> Tabelas: Veiculos, Tickets, Pagamentos';
GO
