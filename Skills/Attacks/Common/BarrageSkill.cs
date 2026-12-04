using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Scrolls.Attacks.Common;
using ArcaneOdyssey.Projectiles;
using ArcaneOdyssey.Projectiles.Magic;
using ArcaneOdyssey.Skills.Base;
using Terraria.DataStructures;

namespace ArcaneOdyssey.Skills.Attacks.Common
{
	public class BarrageSkill : AttackSkill
	{
		public override int Damage => 15;

		public override bool Attack(Player player, Imbuable imbue, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int damage, float knockback)
		{
			imbue.CreateMagicCircle(player, MagicCircleMode.Barrage, false, Shoot, spread: imbue.ApplySpeed(MathHelper.PiOver4 / 2f));
			return false;
		}

		public override int ManaCost => 5;

		public override bool Channel => true;

		public override int Scroll => ModContent.ItemType<BarrageSpell>();

		public override int Shoot => ModContent.ProjectileType<BlastSpell>();

		public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
		{
			if (player.spaceGun)
				mult *= 0f;
		}
	}
}
