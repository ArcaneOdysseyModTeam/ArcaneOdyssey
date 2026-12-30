namespace ArcaneOdyssey.Guidebook.Pages
{
	public class AboutGodSouls : GuidebookPage
	{
		public override ushort PageNum => After<AboutOdysseySystem>();

		public override bool MetConditions(Player player) => (player.ArcaneOdyssey()?.Souls.Count ?? 1) > 1;
	}
}
