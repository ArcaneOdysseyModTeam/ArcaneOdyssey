using ArcaneOdyssey.SigilEffects.Base;
using System;

namespace ArcaneOdyssey.SigilEffects
{
	public class BronzeNoble : SigilEffect
	{
		public override void ModifyWeaponSpeed(Player player, Item item, ref float size)
		{
			if (AOUtils.Singleplayer)
			{
				var count = player.CountUniqueItemInInventory(e => ArcaneOdysseyMod.Sets.SigilEffect[e.type] is BronzeLegion or BronzeKing or BronzeNoble);

				if (count > 0)
					size += MathF.Log10(count) / 3f;
			}
			else
			{
				var count = AOUtils.PlayersThatMeetCondition(e => e.whoAmI != Main.myPlayer && ArcaneOdysseyMod.Sets.SigilEffect[e.PlayerItem().type] is BronzeLegion or BronzeKing or BronzeNoble);

				if (count > 0)
					size += MathF.Log10(count) / AOUtils.PlayerCount;
			}
		}
	}
}
