using Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Api.Service
{
    public interface ISqlService
    {
        List<T>? getDatas<T>(string sp, SqlParameter[] param) where T : class;
        string getjsondata(string sp, SqlParameter[] param);
        T? getData<T>(string sp, SqlParameter[] param) where T : class, new();
        void PostData(string sp, SqlParameter[] param);
    }
}