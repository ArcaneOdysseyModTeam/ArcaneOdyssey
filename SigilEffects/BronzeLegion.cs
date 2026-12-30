using ArcaneOdyssey.SigilEffects.Base;
using System;

namespace ArcaneOdyssey.SigilEffects
{
	public class BronzeLegion : SigilEffect
	{
		public override string Texture => AOUtils.BlockTexture;

		public override void ModifyWeaponSize(Player player, Item item, ref float size)
		{
			var count = player.CountUniqueItemInInventory(e => ArcaneOdysseyMod.Sets.SigilEffect[e.type] is BronzeLegion);

			size += MathF.Log10(count) / 3f;
		}
	}
}
