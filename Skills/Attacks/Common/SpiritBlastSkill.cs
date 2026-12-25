using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Scrolls.Attacks.Common;
using ArcaneOdyssey.Projectiles.Relics;
using ArcaneOdyssey.Skills.Base;
using Terraria.DataStructures;

namespace ArcaneOdyssey.Skills.Attacks.Common
{
	[LegacyName("BlastSkill")]
	public class SpiritBlastSkill : AttackSkill
	{
		public override int Time => 67;

		public override int Damage => 20;

		public override int Scroll => ModContent.ItemType<BlastScroll>();

		public override int Shoot => ModContent.ProjectileType<SpiritBlast>();

		public override float Speed => 7f;

		public override bool Attack(Player player, Imbuable imbue, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int damage, float knockback)
		{
			ActivateAbility(player, imbue);
			return true;
		}
	}
}
