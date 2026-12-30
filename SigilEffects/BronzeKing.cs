using ArcaneOdyssey.Projectiles.Magic.Effects;
using ArcaneOdyssey.SigilEffects.Base;
using System;

namespace ArcaneOdyssey.SigilEffects
{
	public class BronzeKing : SigilEffect
	{
		public override void ModifyWeaponSize(Player player, Item item, ref float size)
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

		public override void OnHit(Player player, Entity source, NPC target, int damage)
		{
			if (player.ownedProjectileCounts[ModContent.ProjectileType<AetherExplosion>()] < 1)
			{
				player.ownedProjectileCounts[ModContent.ProjectileType<AetherExplosion>()]++;
				
				Projectile.NewProjectile(source.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<AetherExplosion>(), damage / 4, 0, player.whoAmI, .75f);
			}
		}
	}
}
