using Microsoft.AspNetCore.Mvc;
using Website.BLL;
using Website.DAL.Models;

namespace Website.PL.Pages
{
	public class UserHomePageModel : HomePageModel
	{
		private readonly SearchService _searchService;
		public List<SearchedGamesDTO>? SearchResults { get; set; }


		public UserHomePageModel(HomePageService service, SearchService searchService) : base(service)
		{
			_searchService = searchService;
		}
		public override async Task OnGet()
		{
			await base.OnGet();
		}

		public async Task<JsonResult> OnGetSearch(string searched)
		{

			if (!string.IsNullOrEmpty(searched))
			{
				SearchResults = await _searchService.SearchGamesAsync(searched);
				var simplifiedResults = SearchResults?.Select(game => new
				{
					game.Id,
					game.Title,
					game.Image
				}).ToList();
				return new JsonResult(simplifiedResults);
			}
			else
			{
				return new JsonResult(new List<SearchedGamesDTO>());
			}
		}



	}
}
