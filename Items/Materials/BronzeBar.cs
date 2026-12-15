using ArcaneOdyssey.Items.Base;
using ArcaneOdyssey.Tiles.Bronze;
using System.Collections.Generic;

namespace ArcaneOdyssey.Items.Materials
{
	public class BronzeBar : BaseItem
	{
		public override void SetStaticDefaults()
		{
			base.SetStaticDefaults();
			Item.ResearchUnlockCount = 25;
		}

		public override ItemRarities Rarity => ItemRarities.Uncommon;

		public override void SetDefaults()
		{
			base.SetDefaults();
			Item.DefaultToPlaceableTile(ModContent.TileType<BronzeBarTile>());
			Item.width = 30;
			Item.height = 24;
		}

		public override int Value => 30;

		public override void ModifyTooltips(List<TooltipLine> tooltips)
		{
			if (DownedBosses.DownedArgos)
			{
				tooltips.Find(e => e.Name.StartsWith("Tooltip") && e.Mod == "Terraria")?.Hide();
			}
		}
	}
}