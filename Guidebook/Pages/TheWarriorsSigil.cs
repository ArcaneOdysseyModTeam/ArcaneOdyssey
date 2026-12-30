using ArcaneOdyssey.Imbues;

namespace ArcaneOdyssey.Guidebook.Pages
{
	public class TheWarriorsSigil : GuidebookPage
	{
		public override ushort PageNum => Before<MagicTypes>();
		public override bool MetConditions(Player player) => player.HasTypeInInventory<WarriorSigil>();
	}
}
