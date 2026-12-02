-- Ejecutar en una copia de laboratorio con los datos de ejemplo.
USE GestionFlota;
GO
SET NOCOUNT ON;
SET XACT_ABORT OFF;

-- La consulta por placa devuelve ABC-101. La consulta por ID devuelve el viaje 1.
EXEC dbo.sp_BuscarVehiculoPorMatricula @Matricula = 'ABC-101';
EXEC dbo.sp_BuscarViajePorId @COD_Viaje = 1;
EXEC dbo.sp_BuscarViajePorId @COD_Viaje = -1; -- Resultado vacío.

-- El historial recupera las filas de VIAJE relacionadas con VEHICULO y CONDUCTOR.
EXEC dbo.sp_ViajesPorVehiculo @Matricula = 'ABC-101';
GO

-- Probar insertar, modificar y eliminar una matrícula temporal.
BEGIN TRY
    BEGIN TRANSACTION;

    IF EXISTS (SELECT 1 FROM dbo.VEHICULO WHERE Matricula = 'QA-CRUD-01')
        THROW 50100, N'La matrícula de prueba QA-CRUD-01 ya existe.', 1;

    EXEC dbo.sp_InsertarVehiculo
        @Matricula = 'QA-CRUD-01', @Marca = 'Prueba', @Modelo = 'Demo',
        @Anio = 2022, @Tipo_comb = 'Gasolina';
    IF NOT EXISTS (SELECT 1 FROM dbo.VEHICULO WHERE Matricula = 'QA-CRUD-01')
        THROW 50101, N'No se insertó el vehículo de prueba.', 1;

    EXEC dbo.sp_ActualizarEstadoVehiculo
        @Matricula = 'QA-CRUD-01', @Estado = 'En taller';
    IF NOT EXISTS (SELECT 1 FROM dbo.VEHICULO
                   WHERE Matricula = 'QA-CRUD-01' AND Estado = 'En taller')
        THROW 50102, N'No se actualizó el estado del vehículo de prueba.', 1;
    EXEC dbo.sp_BuscarVehiculoPorMatricula @Matricula = 'QA-CRUD-01';

    EXEC dbo.sp_EliminarVehiculo @Matricula = 'QA-CRUD-01';
    IF EXISTS (SELECT 1 FROM dbo.VEHICULO WHERE Matricula = 'QA-CRUD-01')
        THROW 50103, N'El vehículo de prueba todavía existe.', 1;

    ROLLBACK TRANSACTION;
    PRINT 'Correcto: insertar, modificar y eliminar.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

-- ABC-101 tiene historial. El intento debe fallar con el número 50010.
BEGIN TRY
    BEGIN TRANSACTION;
    EXEC dbo.sp_EliminarVehiculo @Matricula = 'ABC-101';
    ROLLBACK TRANSACTION;
    THROW 50104, N'Se esperaba que el historial impidiera la eliminación.', 1;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    IF ERROR_NUMBER() <> 50010
        THROW;
    PRINT 'Correcto: se bloqueó la eliminación de ABC-101 por su historial.';
END CATCH;
GO
