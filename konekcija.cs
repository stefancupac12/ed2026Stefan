using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace ed2026Stefan
{
    internal class konekcija
    {
        static public SqlConnection povezi()
        {
            string CS = "Data Source=DESKTOP-A02KV2H\\SQLEXPRESS; Initial Catalog=ed2026b; Integrated Security=True";
            SqlConnection veza = new SqlConnection(CS);
            return veza;
        }
    }
}
