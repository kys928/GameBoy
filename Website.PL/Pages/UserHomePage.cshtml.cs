using Website.BLL;
using Website.DAL;

namespace Website.PL.Pages
{
	public class UserHomePageModel : HomePageModel
	{

		public UserHomePageModel(IDataRepository repository, Registration registration) : base(repository, registration)
		{
		}


	}
}
