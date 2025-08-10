using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_Hadeel.Connect_DB
{
    internal class Connect
    {
        static void Main()
        {

            string connectionString = "Server=DESKTOP-FJCD7M1\\MSSQLSERVERR;Database=HR;User Id=sa;Password=123;";

            string query = "select Id,FullName,Grade from Students";
            //Type of library 
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                //Type of library
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                int x = 1;
                while (x <= 3)
                {
                    reader.Read();

                    int id = Convert.ToInt32(reader["ID"]);
                    string name = reader["FullName"].ToString();
                    double grade = Convert.ToDouble(reader["Grade"]);

                    Console.WriteLine(reader["ID"]);
                    Console.WriteLine(reader["FullName"]);
                    Console.WriteLine(reader["Grade"]);

                    x++;
                }
                conn.Close();
            }
            Console.ReadLine();
        }
    }
}
