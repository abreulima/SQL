using Microsoft.Data.SqlClient;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SqlConnection connection = new SqlConnection(
                "Server=localhost;Database=exemplos;Trusted_Connection=True;TrustServerCertificate=true;"
            );

            SqlCommand command = new SqlCommand("insert into products values (@name, @price)", connection);
            command.Parameters.AddWithValue("@name", "Arroz");
            command.Parameters.AddWithValue("@price", 99);


            connection.Open();
            command.ExecuteNonQuery();
            connection.Close();


        }
    }
}
