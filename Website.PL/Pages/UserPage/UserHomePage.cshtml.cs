using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Website.BLL.Managers;
using Website.BLL.Services.Homepage;
using Website.BLL.Services.Search;
using Website.DAL.DataModel;
using Website.DAL.Models;
using Website.DAL.PurchaseRepo;
using Website.PL.Pages.HomePage;

namespace Website.PL.Pages.UserPage
{
	[Authorize]
	public class UserHomePageModel : HomePageModel
	{
		private readonly SearchService _searchService;
		public List<SearchedGames>? SearchResults { get; set; }
		private readonly IPurchaseRepository _purchaseRepository;
		private readonly UserLoginManager _userLoginManager;

		public List<Games> OwnedGames { get; set; } = new();


		public UserHomePageModel(HomePageService service, SearchService searchService, IPurchaseRepository purchaseRepository) : base(service)
		{
			_searchService = searchService;
			_purchaseRepository = purchaseRepository;

		}
		public override async Task OnGet()
		{
			await base.OnGet();

			if (User.Identity != null && User.Identity.IsAuthenticated)
			{
				int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
				OwnedGames = await _purchaseRepository.GetGameKeysByUserIdAsync(userId);
			}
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
				return new JsonResult(new List<SearchedGames>());
			}
		}




	}
}
