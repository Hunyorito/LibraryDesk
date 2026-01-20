using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryDesk
{
	public class LoanDisplay
	{
		public long Id { get; }

		public string ReaderName { get; }

		public string Title { get; }

		public string Genre { get; }

		public DateTime LoanDate { get; }

		public DateTime DueDate { get; }

		public LoanDisplay(long id, string readerName, string title, string genre, DateTime loanDate, DateTime dueDate)

		{

			Id = id;

			ReaderName = readerName;

			Title = title;

			Genre = genre;

			LoanDate = loanDate;

			DueDate = dueDate;

		}

	}
}
