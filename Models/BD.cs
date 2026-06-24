namespace TurnosPeluqueria_EJ06.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using TurnosPeluqueria_EJ06.Models;


public class BD
{
private static string connectionString = @"Server=localhost;Database=TurnosDB;Integrated Security=True;TrustServerCertificate=True";

    public static List<Turno> ObtenerTurnos()
    {
        List<Turno> turnos = new List<Turno>();
        using(SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = "SELECT * FROM Turnos ORDER BY FechaHora ASC";
            turnos = connection.Query<Turno>(query).ToList();
        }
        return turnos;

    }

    public static void AgregarTurno(Turno t)
    {
        string query = "INSERT INTO Turnos (NombreCliente, Servicio, FechaHora, Estado) VALUES (@pNombre, @pServicio, @pFechaHora, @pEstado)";
        using(SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Execute(query, new{ pNombre = t.NombreCliente, pServicio = t.Servicio, pFechaHora = t.FechaHora, pEstado = t.Estado} );
        }
    }


    public static void CambiarEstado(int id, string nuevoEstado)
    {
        string query = "UPDATE Turnos SET Estado = @pNuevoEstado WHERE id=@pId";
        using(SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Execute(query, new{ pId = id, pNuevoEstado = nuevoEstado} );
        } 
    }
    public static void CambiarFecha(int id, DateTime FechaNueva)
    {
        string query = "UPDATE Turnos SET FechaHora = @pNuevaFecha WHERE id=@pId";
        using(SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Execute(query, new{ pId = id, pNuevaFecha = FechaNueva} );
        } 
    }
}