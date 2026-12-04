using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Scrolls.Attacks.Rare;
using ArcaneOdyssey.Projectiles;
using ArcaneOdyssey.Projectiles.Magic;
using ArcaneOdyssey.Skills.Base;
using Terraria.DataStructures;

namespace ArcaneOdyssey.Skills.Attacks.Rare
{
	public class AnnihilationSkill : AttackSkill
	{
		public override int Damage => 60;
		public override int ManaCost => 200;
		public override float Knockback => 0f;
		public override int Scroll => ModContent.ItemType<AnnihilationScroll>();

		public override int Shoot => ModContent.ProjectileType<AnnihilationSpell>();
		public override float Speed => .3f;

		public override bool Attack(Player player, Imbuable imbue, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int damage, float knockback)
		{
			player.ArcaneOdyssey()?.StartDash(new Annihilation(imbue), -2, imbue, false);
			ActivateAbility(player, imbue);
			imbue.CreateMagicCircle(player, MagicCircleMode.Basic, true, position: player.Bottom, rotation: -MathHelper.PiOver2);
			return false;
		}

		public override bool PreActivate(Player player, Imbuable imbue) => player.ownedProjectileCounts[Shoot] < 1;

		public override int UseStyleID => ItemUseStyleID.HiddenAnimation;

	}
}
