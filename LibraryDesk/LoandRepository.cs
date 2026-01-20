using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace LibraryDesk
{
	public class LoandRepository
	{
		public List<LoanDisplay> GetAllonsWindowBookData()
		{
			var result = new List<LoanDisplay>();
			string connectionString= "Server=localhost;Port=3306;Database=librarydesk;" +
			"User Id=root; Password=;";
			var con=new MySqlConnection(connectionString);
			con.Open();
			string sql = "SELECT l.id l.reader_name, b.title, b.genre, l.loan_date, l.due_date FROM loans l INNER JOIN books b ON l.bool_id=b.id ORDER BY l.id";
			var cmd=new MySqlCommand(sql, con);
			var reader =cmd.ExecuteReader();
			 while (reader.Read())
			{
				var id = reader.GetInt64("id");
				var readerName = reader.GetString("name");
				var title = reader.GetString("title");
				var genre = reader.GetString("genre");
				var loanDate= reader.GetDateTime("loand_date");
				var dueDate = reader.GetDateTime("due_date");
				result.Add(new LoanDisplay(id, readerName, title, genre, loanDate, dueDate));

			}



			return result;
		}
	}
}
