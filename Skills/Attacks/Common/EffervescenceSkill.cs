using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Scrolls.Attacks.Common;
using ArcaneOdyssey.Projectiles.Relics;
using ArcaneOdyssey.Skills.Base;
using Terraria.DataStructures;

namespace ArcaneOdyssey.Skills.Attacks.Common
{
	public class EffervescenceSkill : AttackSkill
	{
		public override int Damage => 50;

		public override int Time => 40;

		public override int Shoot => ModContent.ProjectileType<Effervescence>();

		public override int Scroll => ModContent.ItemType<EffervescenceRite>();

		public override bool Attack(Player player, Imbuable imbue, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int damage, float knockback)
		{
			ActivateAbility(player, imbue);
			return true;
		}

		public override bool PreActivate(Player player, Imbuable imbue) => player.ownedProjectileCounts[Shoot] < 1;
	}
}
