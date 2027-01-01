using MISReports_Api.Compat;
using System;
using System.Collections.Generic;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using MISReports_Api.Models;

namespace MISReports_Api.DAL
{
    public class ErrorGlvochttIntrhmtDAL
    {
        private readonly string _connectionString;

        public ErrorGlvochttIntrhmtDAL()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["HQOracle"];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                throw new ConfigurationErrorsException("The 'HQOracle' connection string is missing or empty in Web.config.");
            _connectionString = settings.ConnectionString;
        }

        private static string GetString(OracleDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? null : Convert.ToString(r.GetValue(i)).Trim();
        }

        private static string GetDate(OracleDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? null : r.GetDateTime(i).ToString("yyyy-MM-dd");
        }

        /// <summary>
        /// Inventory transactions (intrhmt, status 4) that also exist in glvochtt,
        /// for a transaction-date range (both dates inclusive).
        /// </summary>
        public List<ErrorGlvochttIntrhmtModel> GetReport(DateTime fromDate, DateTime toDate)
        {
            const string sql = @"
SELECT t2.dept_id,
       t2.trx_dt,
       t2.doc_pf,
       t2.doc_no,
       t2.status AS inv,
       t1.status AS gl
  FROM glvochtt t1,
       intrhmt  t2
 WHERE t1.doc_no  = t2.doc_no
   AND t1.doc_pf  = t2.doc_pf
   AND t1.dept_id = t2.dept_id
   AND t2.status  = 4
   AND t2.trx_dt >= :fromdate
   AND t2.trx_dt <  :todate
 ORDER BY t2.dept_id, t2.doc_pf, t2.doc_no";

            var list = new List<ErrorGlvochttIntrhmtModel>();

            using (var conn = new OracleConnection(_connectionString))
            using (var cmd = new OracleCommand(sql, conn))
            {
                cmd.BindByName = true;
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.Add("fromdate", OracleDbType.Date).Value = fromDate.Date;
                // exclusive upper bound so the whole "to" day is included (same as <= TO_DATE(to) for date-only values, plus any time part)
                cmd.Parameters.Add("todate", OracleDbType.Date).Value = toDate.Date.AddDays(1);

                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new ErrorGlvochttIntrhmtModel
                        {
                            DeptId = GetString(r, "dept_id"),
                            TrxDt = GetDate(r, "trx_dt"),
                            DocPf = GetString(r, "doc_pf"),
                            DocNo = GetString(r, "doc_no"),
                            InvStatus = GetString(r, "inv"),
                            GlStatus = GetString(r, "gl"),
                        });
                    }
                }
            }

            return list;
        }
    }
}
