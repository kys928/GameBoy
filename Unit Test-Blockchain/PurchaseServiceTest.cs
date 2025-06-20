using Moq;
using Website.BLL.GameNFTService;
using Website.DAL.Models;
using Website.DAL.PurchaseRepo;

namespace Website.BLL.Tests
{
	public class PurchaseServiceTests
	{
		private readonly Mock<IPurchaseRepository> _mockRepo;
		private readonly Mock<IGameNFTService> _mockNftService;
		private readonly PurchaseService _service;

		public PurchaseServiceTests()
		{
			_mockRepo = new Mock<IPurchaseRepository>();
			_mockNftService = new Mock<IGameNFTService>();
			_service = new PurchaseService(_mockRepo.Object, _mockNftService.Object);
		}

		[Fact]
		public async Task PurchaseGameAsync_WhenUserAlreadyOwnsGame_ReturnsFalse()
		{
			// Arrange
			_mockRepo.Setup(r => r.UserOwnsGameKeyAsync(It.IsAny<int>(), It.IsAny<int>()))
					.ReturnsAsync(true);

			// Act
			var result = await _service.PurchaseGameAsync(1, 1);

			// Assert
			Assert.False(result);
			_mockNftService.Verify(s => s.PurchaseGameNFTAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
			_mockRepo.Verify(r => r.AssignGameKeyToUserAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
		}

		[Fact]
		public async Task PurchaseGameAsync_WhenBlockchainFails_ReturnsFalse()
		{
			// Arrange
			_mockRepo.Setup(r => r.UserOwnsGameKeyAsync(It.IsAny<int>(), It.IsAny<int>()))
					.ReturnsAsync(false);
			_mockNftService.Setup(s => s.PurchaseGameNFTAsync(It.IsAny<int>(), It.IsAny<int>()))
						 .ReturnsAsync("");

			// Act
			var result = await _service.PurchaseGameAsync(1, 1);

			// Assert
			Assert.False(result);
			_mockRepo.Verify(r => r.AssignGameKeyToUserAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
		}

		[Fact]
		public async Task PurchaseGameAsync_WhenSuccessful_ReturnsTrue()
		{
			// Arrange
			const string txHash = "0x123abc";
			_mockRepo.Setup(r => r.UserOwnsGameKeyAsync(It.IsAny<int>(), It.IsAny<int>()))
					.ReturnsAsync(false);
			_mockNftService.Setup(s => s.PurchaseGameNFTAsync(It.IsAny<int>(), It.IsAny<int>()))
						 .ReturnsAsync(txHash);
			_mockRepo.Setup(r => r.AssignGameKeyToUserAsync(It.IsAny<int>(), It.IsAny<int>(), txHash))
					.ReturnsAsync(true);

			// Act
			var result = await _service.PurchaseGameAsync(1, 1);

			// Assert
			Assert.True(result);
			_mockRepo.Verify(r => r.AssignGameKeyToUserAsync(1, 1, txHash), Times.Once);
		}

		[Fact]
		public async Task UserOwnsGameKeyAsync_DelegatesToRepository()
		{
			// Arrange
			_mockRepo.Setup(r => r.UserOwnsGameKeyAsync(1, 1))
					.ReturnsAsync(true);

			// Act
			var result = await _service.UserOwnsGameKeyAsync(1, 1);

			// Assert
			Assert.True(result);
			_mockRepo.Verify(r => r.UserOwnsGameKeyAsync(1, 1), Times.Once);
		}

		[Fact]
		public async Task GetGameKeysByUserIdAsync_ReturnsMappedDTOs()
		{
			// Arrange
			var gameKeys = new List<GameKey>
			{
				new GameKey
				{
					ActivationCode = "CODE1",
					TransactionHash = "HASH1",
					PurchaseDate = DateTime.UtcNow,
					GameId = 1,
					Game = new Games { GameID = 1, Title = "Game 1" }
				},
				new GameKey
				{
					ActivationCode = "CODE2",
					TransactionHash = "HASH2",
					PurchaseDate = DateTime.UtcNow,
					GameId = 2,
					Game = new Games { GameID = 2, Title = "Game 2" }
				}
			};

			_mockRepo.Setup(r => r.GetGameKeysByUserIdAsync(1))
					.ReturnsAsync(gameKeys);

			// Act
			var result = await _service.GetGameKeysByUserIdAsync(1);

			// Assert
			Assert.Equal(2, result.Count);
			Assert.Equal("Game 1", result[0].GameTitle);
			Assert.Equal("HASH1", result[0].TransactionHash);
			Assert.Equal("Game 2", result[1].GameTitle);
			Assert.Equal("HASH2", result[1].TransactionHash);
		}

		[Fact]
		public async Task GetGameKeyDtoAsync_WhenKeyExists_ReturnsDTO()
		{
			// Arrange
			var gameKey = new GameKey
			{
				ActivationCode = "CODE1",
				TransactionHash = "HASH1",
				PurchaseDate = DateTime.UtcNow,
				GameId = 1,
				Game = new Games { GameID = 1, Title = "Game 1" }
			};

			_mockRepo.Setup(r => r.GetGameKeyAsync(1, 1))
					.ReturnsAsync(gameKey);

			// Act
			var result = await _service.GetGameKeyDtoAsync(1, 1);

			// Assert
			Assert.NotNull(result);
			Assert.Equal("Game 1", result.GameTitle);
			Assert.Equal("HASH1", result.TransactionHash);
		}

		[Fact]
		public async Task GetGameKeyDtoAsync_WhenKeyDoesNotExist_ReturnsNull()
		{
			// Arrange
			_mockRepo.Setup(r => r.GetGameKeyAsync(1, 1))
					.ReturnsAsync((GameKey)null);

			// Act
			var result = await _service.GetGameKeyDtoAsync(1, 1);

			// Assert
			Assert.Null(result);
		}

		[Fact]
		public async Task PurchaseGameAsync_WhenDatabaseFails_ReturnsFalse()
		{
			// Arrange
			_mockRepo.Setup(r => r.UserOwnsGameKeyAsync(1, 1)).ReturnsAsync(false);
			_mockNftService.Setup(s => s.PurchaseGameNFTAsync(1, 1))
						  .ReturnsAsync("0x123");
			_mockRepo.Setup(r => r.AssignGameKeyToUserAsync(1, 1, "0x123"))
					.ThrowsAsync(new Exception("DB error"));

			// Act & Assert
			await Assert.ThrowsAsync<Exception>(() => _service.PurchaseGameAsync(1, 1));
		}

		[Fact]
		public async Task PurchaseGameAsync_WhenTxHashValidButDBAssignmentFails_ReturnsFalse()
		{
			// Arrange
			_mockRepo.Setup(r => r.UserOwnsGameKeyAsync(1, 1)).ReturnsAsync(false);
			_mockNftService.Setup(s => s.PurchaseGameNFTAsync(1, 1))
						  .ReturnsAsync("0x123");
			_mockRepo.Setup(r => r.AssignGameKeyToUserAsync(1, 1, "0x123"))
					.ReturnsAsync(false); // DB returns false

			// Act
			var result = await _service.PurchaseGameAsync(1, 1);

			// Assert
			Assert.False(result);
		}
	}
}