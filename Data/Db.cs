using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace DoctorMS
{
    public static class Db
    {
        static SqlCommand Cmd(string sql, object[] p)
        {
            var c = new SqlCommand(sql, new SqlConnection(ConfigurationManager.ConnectionStrings["Db"].ConnectionString));
            // parameters are named @p0, @p1, ...
            for (int i = 0; i < p.Length; i++) c.Parameters.AddWithValue("@p" + i, p[i]);
            return c;
        }
        public static DataTable Query(string sql, params object[] p)
        {
            using (var c = Cmd(sql, p))
            using (c.Connection)
            using (var a = new SqlDataAdapter(c))
            {
                var t = new DataTable(); a.Fill(t); return t;
            }
        }
        public static int Execute(string sql, params object[] p)
        {
            using (var c = Cmd(sql, p))
            using (c.Connection) { c.Connection.Open(); return c.ExecuteNonQuery(); }
        }
        public static string Hash(string s)
        {
            using (var h = SHA256.Create())
                return BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(s))).Replace("-", "").ToLower();
        }
    }
}
