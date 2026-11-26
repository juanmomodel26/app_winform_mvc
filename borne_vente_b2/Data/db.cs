using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace borne_vente_b2.Data
{
    internal class db
    {
        public DataTable BDD(string requete)
        {
            string connectionString = $"server=localhost;database= bornemvc;User Id=root;Password=caribou;Allow User Variables=True";

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (var command = new MySqlConnector.MySqlDataAdapter(requete, connection))
                {
                    try
                    {
                        var table = new System.Data.DataTable();
                        command.Fill(table);
                        return table;
                    }
                    catch (Exception e)
                    {
                        MessageBox.Show(e.ToString(), requete);
                        return new DataTable();
                    }
                }
            }
        }
    }
}
