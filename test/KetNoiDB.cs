using System.Data.SqlClient;

namespace QLYDOAN
{
    public class KetNoiDB
    {
        // Nếu máy bạn không dùng SQLEXPRESS, hãy sửa dòng này.
        // Ví dụ:
        // Data Source=localhost
        // Data Source=(localdb)\MSSQLLocalDB
        // Data Source=TÊN_MÁY\SQLEXPRESS

        public static string ChuoiKetNoi =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=QLYDOAN;Integrated Security=True";

        public static SqlConnection LayKetNoi()
        {
            return new SqlConnection(ChuoiKetNoi);
        }
    }
}
