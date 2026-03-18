using System;
using System.Collections.Generic;
using System.Text;
using System.Data.Common;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace BizLayer.Utilities
{
    public class HISDbConnection:IHISDBconnection
    {
        private readonly IConfiguration _configuration;
        public HISDbConnection(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        private DbConnection connection = null;
        public DbConnection Connection()
        {
            //connection = new NpgsqlConnection(_configuration.GetConnectionString("npgsqlConnection"));
            connection = new SqlConnection(_configuration.GetConnectionString("HIS"));
            try
            {
                if (connection.State == System.Data.ConnectionState.Broken || connection.State == System.Data.ConnectionState.Closed)
                    connection.Open();
                if (connection.State == System.Data.ConnectionState.Open)
                {
                    return connection;
                }
            }
            catch (Exception ex)
            {
                //throw new Exception(ex.Message);
            }

            //}
            return connection;
        }
    }
}
