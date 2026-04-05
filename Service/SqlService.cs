using System.Data;
using System.Security.Cryptography.Pkcs;
using System.Text;
using Api.Service;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace Api.Service
{
    public class SqlService : ISqlService
    {
        private readonly IConfiguration _configuration;
        public SqlService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public List<T>? getDatas<T>(string sp, SqlParameter[] param) where T : class
        {
            using (SqlConnection conn = new SqlConnection(_configuration?.GetConnectionString("DefaultConnection")?.ToString()))
            {
                conn.Open();

                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sp;
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    param.ToList().ForEach(a =>
                    {
                        cmd.Parameters.Add(a);
                    });
                    var reader = cmd.ExecuteReader();
                    var jsonResult = new StringBuilder();
                    if (!reader.HasRows)
                    {
                        jsonResult.Append("[]");
                    }
                    else
                    {
                        while (reader.Read())
                        {
                            jsonResult.Append(reader.GetValue(0).ToString());
                        }
                    }
                    List<T> data = new List<T>();
                    try
                    {
                        data = JsonConvert.DeserializeObject<List<T>>(jsonResult.ToString());
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Deserialization Error: " + ex.Message);
                    }
                    return data ?? new List<T>();
                }
            }
        }
        public string getjsondata(string sp, SqlParameter[] param)
        {
            GC.Collect();

            using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection").ToString()))
            {
                conn.Open();
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sp;
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    param.ToList().ForEach(a =>
                    {
                        cmd.Parameters.Add(a);
                    });
                    var jsonResult = new StringBuilder();
                    var reader = cmd.ExecuteReader();
                    if (!reader.HasRows)
                    {
                        jsonResult.Append("[]");
                    }
                    else
                    { 
                        while (reader.Read())
                        {
                            jsonResult.Append(reader.GetValue(0).ToString());
                        }
                    }
                    return jsonResult.ToString();
                }
                

            }
        }
        public T? getData<T>(string sp, SqlParameter[] param) where T : class, new()
        {
            using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection").ToString()))
            {
                conn.Open();
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sp;
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    param.ToList().ForEach(a =>
                    {
                        cmd.Parameters.Add(a);
                    });
                    var jsonResult = new StringBuilder();
                    var reader = cmd.ExecuteReader();
                    if (!reader.HasRows)
                    {
                        jsonResult.Append("[]");
                    }
                    else
                    {
                        while (reader.Read())
                        {
                            jsonResult.Append(reader.GetValue(0).ToString());
                        }
                    }
                    T data = new();
                    try
                    {
                        data = JsonConvert.DeserializeObject<T>(jsonResult.ToString());
                    }
                    catch
                    {

                    }
                    return data;
                }
                
            }
        }

        public void PostData(string sp, SqlParameter[] param)
        {
            using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection").ToString()))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = sp;
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        param.ToList().ForEach(a =>
                        {
                            cmd.Parameters.Add(a);
                        });

                        var jsonResult = new StringBuilder();
                        var reader = cmd.ExecuteNonQuery();
                        transaction.Commit();
                    }

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw;
                }
                finally
                {
                    
                }
            }
        }


    }


}