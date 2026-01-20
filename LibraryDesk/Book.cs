using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryDesk
{
	public class Book
	{
		public long Id { get; }
		public string Title { get;}
		public string Author { get; }
		public string Gender { get; }
		public  Book(long id,string title, string author, string gender)
		{
			Id = id;
			Title = title;
			Author = author;
			Gender = gender;
		}
	}
}
