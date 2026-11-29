:ON ERROR EXIT
-- SQLCMD/SSMS en modo SQLCMD. Iniciar en master desde la raíz del repositorio.
IF CONVERT(INT, SERVERPROPERTY('EngineEdition')) IN (5, 8) OR DB_NAME() <> N'master'
    THROW 50001, N'Conéctate a master en un SQL Server local de pruebas.', 1;
IF DB_ID(N'BurgerBite_Demo') IS NULL EXEC(N'CREATE DATABASE [BurgerBite_Demo]');
GO
USE [BurgerBite_Demo];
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
:r Database/07_Datos_Demostracion.sql
GO
