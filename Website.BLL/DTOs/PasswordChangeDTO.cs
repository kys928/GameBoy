namespace Website.BLL.DTOs
{
	public sealed class PasswordChangeDTO // Immutable DTO
	{
		public int UserId { get; init; }
		public string CurrentPassword { get; init; }
		public string NewPassword { get; init; }
	}
}
