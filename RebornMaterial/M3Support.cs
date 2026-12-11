using Dalamud.Utility;

namespace RebornMaterial;

public static class M3Support
{
	public const string DiscordInvite = "https://discord.gg/p54TZMPnC9";

	public const string DiscordActionId = "m3_discord";

	public static M3WindowAction DiscordAction { get; } = new(DiscordActionId, FontAwesomeIcon.Comments, "Join the Discord");

	public static void OpenDiscord()
	{
		Util.OpenLink(DiscordInvite);
	}

	public static bool HandleWindowAction(in M3WindowAction action)
	{
		if (action.Id != DiscordActionId)
		{
			return false;
		}

		OpenDiscord();
		return true;
	}

	public static bool DiscordButton(string id = "##m3_discord_button", float? width = null)
	{
		if (!M3Widgets.Button(id, "Discord", M3ButtonStyle.Outlined, FontAwesomeIcon.Comments, width, tooltip: "Join the Discord"))
		{
			return false;
		}

		OpenDiscord();
		return true;
	}
}
