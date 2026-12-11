-- Base de datos relacional de ORIGEN (reseñas). Solo para pruebas locales.
IF DB_ID('ReviewsDb') IS NULL CREATE DATABASE ReviewsDb;
GO
USE ReviewsDb;
GO
CREATE TABLE dbo.Reviews (
    ReviewId     INT IDENTITY(1,1) PRIMARY KEY,
    CustomerName NVARCHAR(120) NULL,
    ReviewText   NVARCHAR(MAX) NOT NULL,
    Rating       TINYINT       NULL,
    CreatedAt    DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME()
);
INSERT INTO dbo.Reviews (CustomerName, ReviewText, Rating, CreatedAt) VALUES
 (N'Juan Alcántara', N'La entrega fue puntual y el producto es de calidad', 5, '2026-02-01'),
 (N'Sofía Reyes',    N'El soporte tardó tres días en responder',          2, '2026-02-02'),
 (N'Miguel Ortiz',   N'Relación precio-calidad aceptable',                 4, '2026-02-03');
GO
