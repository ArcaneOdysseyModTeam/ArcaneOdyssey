using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Scrolls.Attacks.Common;
using ArcaneOdyssey.Projectiles.Berserker;
using ArcaneOdyssey.Skills.Base;
using Terraria.DataStructures;

namespace ArcaneOdyssey.Skills.Attacks.Common
{
	public class SmashSkill : AttackSkill
	{
		public override int Damage => 30;

		public override int Shoot => ModContent.ProjectileType<ShockwaveSmash>();

		public override int Scroll => ModContent.ItemType<SmashScroll>();

		public override float Speed => 5f;

		public override bool Attack(Player player, Imbuable imbue, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int damage, float knockback)
		{
			ActivateAbility(player, imbue);
			return true;
		}
	}
}
