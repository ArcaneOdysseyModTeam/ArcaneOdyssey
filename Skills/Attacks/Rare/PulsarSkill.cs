using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Scrolls.Attacks.Rare;
using ArcaneOdyssey.Projectiles.Magic;
using ArcaneOdyssey.Skills.Base;
using Terraria.Audio;
using Terraria.DataStructures;

namespace ArcaneOdyssey.Skills.Attacks.Rare
{
	public class PulsarSkill : AttackSkill
	{
		public override int Damage => 70;

		public override float Speed => 30f;

		public override int Shoot => ModContent.ProjectileType<PulsarSpell>();

		public override int ManaCost => 50;

		public override int Scroll => ModContent.ItemType<PulsarScroll>();

		public override SoundStyle? ExtraSound => SoundID.Item84;

		public override bool Attack(Player player, Imbuable imbue, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int damage, float knockback)
		{
			imbue.CreateMagicCircle(player, Projectiles.MagicCircleMode.Basic, true, Shoot, AltUsing);
			return false;
		}

		public override bool PreActivate(Player player, Imbuable imbue) => player.ownedProjectileCounts[Shoot] < 1;
	}
}
