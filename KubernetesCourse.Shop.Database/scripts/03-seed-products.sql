USE [KubernetesCourseShop];
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE Id = '11111111-1111-1111-1111-111111111111')
BEGIN
    INSERT INTO dbo.Products (Id, Name, Description, Price, Stock)
    VALUES
    ('11111111-1111-1111-1111-111111111111', N'Laptop Kubernetes', N'Laptop para laboratorios de contenedores.', 1200.00, 10),
    ('22222222-2222-2222-2222-222222222222', N'Mouse DevOps', N'Mouse inalambrico para operadores de clusters.', 25.00, 50),
    ('33333333-3333-3333-3333-333333333333', N'Teclado YAML', N'Teclado mecanico para escribir manifiestos.', 45.00, 35),
    ('44444444-4444-4444-4444-444444444444', N'Monitor Cluster', N'Monitor de 27 pulgadas para dashboards.', 280.00, 20);
END
GO
