using System.Data;
using Microsoft.Data.SqlClient;
using GestionFlota.Modelos;

namespace GestionFlota.Datos;

/// PERSONA 5 - Acceso a datos de VIAJE.
public static class ViajeDAO
{
    public static DataTable PorVehiculo(string matricula) =>
        DataHelper.Consultar("dbo.sp_ViajesPorVehiculo",
            new SqlParameter("@Matricula", matricula));

    public static Viaje? BuscarPorId(int codigo)
    {
        using SqlConnection cn = Conexion.Crear();
        using SqlCommand cmd = new("dbo.sp_BuscarViajePorId", cn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.Add("@COD_Viaje", SqlDbType.Int).Value = codigo;

        cn.Open();
        using SqlDataReader lector = cmd.ExecuteReader();
        if (!lector.Read())
            return null;

        return new Viaje
        {
            COD_Viaje = lector.GetInt32(lector.GetOrdinal("COD_Viaje")),
            Matricula = lector.GetString(lector.GetOrdinal("Matricula")),
            Cedula = lector.GetString(lector.GetOrdinal("Cedula")),
            Fecha = lector.GetDateTime(lector.GetOrdinal("Fecha")),
            Origen = lector.GetString(lector.GetOrdinal("Origen")),
            Destino = lector.GetString(lector.GetOrdinal("Destino")),
            Km_inicial = lector.GetInt32(lector.GetOrdinal("Km_inicial")),
            Km_final = lector.GetInt32(lector.GetOrdinal("Km_final")),
            Litros_consumidos = lector.GetDecimal(lector.GetOrdinal("Litros_consumidos"))
        };
    }

    /// <summary>Registra el viaje y devuelve el código generado.</summary>
    public static int Registrar(Viaje v)
    {
        SqlParameter salida = DataHelper.ParametroSalida("@COD_Viaje");

        DataHelper.Ejecutar("dbo.sp_RegistrarViaje",
            new SqlParameter("@Matricula", v.Matricula),
            new SqlParameter("@Cedula", v.Cedula),
            new SqlParameter("@Fecha", v.Fecha.Date),
            new SqlParameter("@Origen", v.Origen),
            new SqlParameter("@Destino", v.Destino),
            new SqlParameter("@Km_inicial", v.Km_inicial),
            new SqlParameter("@Km_final", v.Km_final),
            new SqlParameter("@Litros", v.Litros_consumidos),
            salida);

        return (int)salida.Value;
    }
}
