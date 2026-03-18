using BizLayer.Interface;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace BizLayer.Utilities
{
    public class Common
    {
        private readonly IDBConnection _dBConnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public Common(IDBConnection dBConnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public DataTable Getdatatabledata(string Spname)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    con.Open();
                    string SpName = Spname;
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = command.ExecuteReader();
                    dtResult.Load(dr);
                }
            }
            catch(Exception ex)
            {

            }
            return dtResult;
        }
        public DataSet GetDataset(string Spname)
        {
            DataSet dsResult = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    con.Open();
                    string SpName = Spname;
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    da.Fill(dsResult);
                }
            }
            catch(Exception ex)
            {

            }
            return dsResult;
        }
    }
}
