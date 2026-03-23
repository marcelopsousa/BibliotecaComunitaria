USE [master]
GO
/****** Object:  Database [BibliotecaComunitariaDb]    Script Date: 23/03/2026 09:15:34 ******/
CREATE DATABASE [BibliotecaComunitariaDb]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'BibliotecaComunitariaDb', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL17.SQLEXPRESS\MSSQL\DATA\BibliotecaComunitariaDb.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'BibliotecaComunitariaDb_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL17.SQLEXPRESS\MSSQL\DATA\BibliotecaComunitariaDb_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT, LEDGER = OFF
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [BibliotecaComunitariaDb].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET ARITHABORT OFF 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET  DISABLE_BROKER 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET RECOVERY SIMPLE 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET  MULTI_USER 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET DB_CHAINING OFF 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET QUERY_STORE = ON
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [BibliotecaComunitariaDb]
GO
/****** Object:  Table [dbo].[Emprestimos]    Script Date: 23/03/2026 09:15:34 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Emprestimos](
	[Id] [uniqueidentifier] NOT NULL,
	[LivroId] [uniqueidentifier] NOT NULL,
	[DataEmprestimo] [datetime2](7) NOT NULL,
	[DataDevolucao] [datetime2](7) NULL,
	[Status] [int] NOT NULL,
 CONSTRAINT [PK_Emprestimos] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Livros]    Script Date: 23/03/2026 09:15:34 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Livros](
	[Id] [uniqueidentifier] NOT NULL,
	[Titulo] [nvarchar](200) NOT NULL,
	[Autor] [nvarchar](150) NOT NULL,
	[AnoPublicacao] [int] NOT NULL,
	[QuantidadeDisponivel] [int] NOT NULL,
 CONSTRAINT [PK_Livros] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Index [IX_Emprestimos_LivroId]    Script Date: 23/03/2026 09:15:34 ******/
CREATE NONCLUSTERED INDEX [IX_Emprestimos_LivroId] ON [dbo].[Emprestimos]
(
	[LivroId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Emprestimos]  WITH CHECK ADD  CONSTRAINT [FK_Emprestimos_Livros] FOREIGN KEY([LivroId])
REFERENCES [dbo].[Livros] ([Id])
GO
ALTER TABLE [dbo].[Emprestimos] CHECK CONSTRAINT [FK_Emprestimos_Livros]
GO
/****** Object:  StoredProcedure [dbo].[Cliente_Atualizar]    Script Date: 23/03/2026 09:15:34 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[Cliente_Atualizar]
(
    @IdCliente        INT,
    @NomeEmpresa      VARCHAR(150),
    @IdPorteEmpresa   TINYINT
)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Cliente
        WHERE IdCliente = @IdCliente
    )
    BEGIN
        RAISERROR('Cliente não encontrado.', 16, 1);
        RETURN;
    END

    IF LTRIM(RTRIM(ISNULL(@NomeEmpresa, ''))) = ''
    BEGIN
        RAISERROR('O nome da empresa é obrigatório.', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.PorteEmpresa
        WHERE IdPorteEmpresa = @IdPorteEmpresa
    )
    BEGIN
        RAISERROR('Porte da empresa inválido.', 16, 1);
        RETURN;
    END

    UPDATE dbo.Cliente
       SET NomeEmpresa = LTRIM(RTRIM(@NomeEmpresa)),
           IdPorteEmpresa = @IdPorteEmpresa,
           DataUltimaAlteracao = SYSDATETIME()
     WHERE IdCliente = @IdCliente;

    SELECT 
        c.IdCliente,
        c.NomeEmpresa,
        c.IdPorteEmpresa,
        p.Nome AS NomePorteEmpresa,
        c.DataCadastro,
        c.DataUltimaAlteracao,
        c.Ativo
    FROM dbo.Cliente c
    INNER JOIN dbo.PorteEmpresa p
        ON p.IdPorteEmpresa = c.IdPorteEmpresa
    WHERE c.IdCliente = @IdCliente;
END
GO
/****** Object:  StoredProcedure [dbo].[Cliente_Inativar]    Script Date: 23/03/2026 09:15:34 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[Cliente_Inativar]
(
    @IdCliente INT
)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Cliente
        WHERE IdCliente = @IdCliente
    )
    BEGIN
        RAISERROR('Cliente não encontrado.', 16, 1);
        RETURN;
    END

    UPDATE dbo.Cliente
       SET Ativo = 0,
           DataUltimaAlteracao = SYSDATETIME()
     WHERE IdCliente = @IdCliente;

    SELECT 1 AS Sucesso;
END
GO
/****** Object:  StoredProcedure [dbo].[Cliente_Inserir]    Script Date: 23/03/2026 09:15:34 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[Cliente_Inserir]
(
    @NomeEmpresa     VARCHAR(150),
    @IdPorteEmpresa  TINYINT
)
AS
BEGIN
    SET NOCOUNT ON;

    IF LTRIM(RTRIM(ISNULL(@NomeEmpresa, ''))) = ''
    BEGIN
        RAISERROR('O nome da empresa é obrigatório.', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.PorteEmpresa
        WHERE IdPorteEmpresa = @IdPorteEmpresa
    )
    BEGIN
        RAISERROR('Porte da empresa inválido.', 16, 1);
        RETURN;
    END

    INSERT INTO dbo.Cliente
    (
        NomeEmpresa,
        IdPorteEmpresa,
        DataUltimaAlteracao,
        Ativo
    )
    VALUES
    (
        LTRIM(RTRIM(@NomeEmpresa)),
        @IdPorteEmpresa,
        NULL,
        1
    );

    SELECT 
        c.IdCliente,
        c.NomeEmpresa,
        c.IdPorteEmpresa,
        p.Nome AS NomePorteEmpresa,
        c.DataCadastro,
        c.DataUltimaAlteracao,
        c.Ativo
    FROM dbo.Cliente c
    INNER JOIN dbo.PorteEmpresa p
        ON p.IdPorteEmpresa = c.IdPorteEmpresa
    WHERE c.IdCliente = SCOPE_IDENTITY();
END
GO
/****** Object:  StoredProcedure [dbo].[Cliente_Listar]    Script Date: 23/03/2026 09:15:34 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[Cliente_Listar]
(
    @SomenteAtivos BIT = 1
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        c.IdCliente,
        c.NomeEmpresa,
        c.IdPorteEmpresa,
        p.Nome AS NomePorteEmpresa,
        c.DataCadastro,
        c.DataUltimaAlteracao,
        c.Ativo
    FROM dbo.Cliente c
    INNER JOIN dbo.PorteEmpresa p
        ON p.IdPorteEmpresa = c.IdPorteEmpresa
    WHERE (@SomenteAtivos = 0 OR c.Ativo = 1)
    ORDER BY c.NomeEmpresa;
END
GO
/****** Object:  StoredProcedure [dbo].[Cliente_ObterPorId]    Script Date: 23/03/2026 09:15:34 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[Cliente_ObterPorId]
(
    @IdCliente INT
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        c.IdCliente,
        c.NomeEmpresa,
        c.IdPorteEmpresa,
        p.Nome AS NomePorteEmpresa,
        c.DataCadastro,
        c.DataUltimaAlteracao,
        c.Ativo
    FROM dbo.Cliente c
    INNER JOIN dbo.PorteEmpresa p
        ON p.IdPorteEmpresa = c.IdPorteEmpresa
    WHERE c.IdCliente = @IdCliente;
END
GO
/****** Object:  StoredProcedure [dbo].[PorteEmpresa_Listar]    Script Date: 23/03/2026 09:15:34 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[PorteEmpresa_Listar]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        IdPorteEmpresa,
        Nome
    FROM dbo.PorteEmpresa
    ORDER BY IdPorteEmpresa;
END
GO
USE [master]
GO
ALTER DATABASE [BibliotecaComunitariaDb] SET  READ_WRITE 
GO
