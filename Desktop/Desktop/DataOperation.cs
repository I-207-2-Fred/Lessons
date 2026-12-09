using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desktop
{
    internal class DataOperation
    {
        SqlConnection connection = new SqlConnection("TrustServerCertificate=True;" +
                "Integrated Security=SSPI;" +
                "Persist Security Info=False;" +
                "User ID=24300455;" +
                "Initial Catalog=TimurSchool;" +
                "Data Source=KLABSQLW19S1,49172\r\n");
        SqlDataAdapter adapter;
        DataTable datatable;


    private void GenerationCommand(string SelectCommand)
        {
            adapter = new SqlDataAdapter(SelectCommand, connection);
            if (connection.State != ConnectionState.Open)
            connection.Open();
            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
            adapter.DeleteCommand = builder.GetDeleteCommand(true);
            adapter.InsertCommand = builder.GetInsertCommand(true);
            adapter.UpdateCommand = builder.GetUpdateCommand(true);
        }
        public DataTable GetData(string SelectCommand)
        {
            GenerationCommand(SelectCommand);
            datatable = new DataTable();
            adapter.Fill(datatable);
            return datatable;
        }
        public int SaveAll()
        {
            var affectedRows = adapter.Update(datatable);
            return affectedRows;

        }
    }
}
