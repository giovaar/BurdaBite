:ON ERROR EXIT
-- SQLCMD/SSMS en modo SQLCMD. Iniciar en master desde la raíz del repositorio.
IF ISNULL(CONVERT(int, SERVERPROPERTY('IsLocalDB')), 0) <> 1 OR DB_NAME() <> N'master'
    THROW 50001, N'Conéctate a master en un SQL Server local de pruebas.', 1;
IF DB_ID(N'BurgerBite_Demo') IS NOT NULL THROW 50001, N'La base ya existe. Usa otra instancia LocalDB vacía.', 1;
-- LocalDB comparte la carpeta inicial entre instancias: separa los archivos para no sobrescribir otra copia.
DECLARE @Instancia nvarchar(128) = COALESCE(CONVERT(nvarchar(128), SERVERPROPERTY('InstanceName')), N'Local');
DECLARE @RutaDatos nvarchar(260) = CONVERT(nvarchar(260), SERVERPROPERTY('InstanceDefaultDataPath'));
DECLARE @RutaLog nvarchar(260) = CONVERT(nvarchar(260), SERVERPROPERTY('InstanceDefaultLogPath'));
IF RIGHT(@RutaDatos, 1) <> N'\' SET @RutaDatos += N'\';
IF RIGHT(@RutaLog, 1) <> N'\' SET @RutaLog += N'\';
DECLARE @Mdf nvarchar(520) = @RutaDatos + N'BurgerBite_Demo_' + @Instancia + N'.mdf';
DECLARE @Ldf nvarchar(520) = @RutaLog + N'BurgerBite_Demo_' + @Instancia + N'_log.ldf';
DECLARE @Crear nvarchar(max) = N'CREATE DATABASE [BurgerBite_Demo] ON PRIMARY '
    + N'(NAME = N''BurgerBite_Demo_Data'', FILENAME = N''' + REPLACE(@Mdf, N'''', N'''''') + N''') '
    + N'LOG ON (NAME = N''BurgerBite_Demo_Log'', FILENAME = N''' + REPLACE(@Ldf, N'''', N'''''') + N''');';
EXEC(@Crear);
GO
USE [BurgerBite_Demo];
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO
IF EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0)
    THROW 50001, N'Conéctate a una base vacía BurgerBite_Demo.', 1;
GO
:r Database/01_Tablas_Principales.sql
GO
:r Database/02_Pedidos_Pagos.sql
GO
:r Database/03_Gestion_Comercial.sql
GO
:r Database/04_Procedimientos_CRUD.sql
:r Database/05_Procedimientos_Operaciones.sql
:r Database/06_Vistas_Informes.sql
:r Database/08_Seguridad.sql
:r Database/10_Contrato_Publico.sql
:r Database/12_Propuesta_Promociones_Usuario.sql
:r Database/13_Propuesta_Administracion.sql
:r Database/17_Insumos.sql
:r Database/15_Datos_Burda_Local.sql
:r Database/18_Academico_Local.sql
GO
