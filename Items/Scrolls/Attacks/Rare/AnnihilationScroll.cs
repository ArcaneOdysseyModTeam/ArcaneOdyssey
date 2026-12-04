using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Base;
using ArcaneOdyssey.Projectiles.Magic;
using ArcaneOdyssey.Skills.Attacks.Rare;
using ArcaneOdyssey.Skills.Base;

namespace ArcaneOdyssey.Items.Scrolls.Attacks.Rare
{
	public class AnnihilationScroll : RareScroll
	{
		public override bool MetConditions() => NPC.downedMechBossAny;
		public override bool CanHaveMagic => true;
		public override ModSkill Skill => ModContent.GetInstance<AnnihilationSkill>();
	}

	public class Annihilation(Imbuable imbue) : ModDash(imbue.Item)
	{
		public override bool Immune => false;

		public override bool LocksPlayer => true;

		public override float DashSpeed => 23;

		public override int Cooldown => 0;

		public override int DashMax => 10;

		public override bool ContactDamage => false;

		public override bool OnHit(Player player, NPC target) => false;

		public override void OnEnd(Player player)
		{
			AOUtils.ShootProjectile(Source.GetSource_ItemUse(player), player.Center, player.SafeDirectionTo(Main.MouseWorld) * 10, ModContent.ProjectileType<AnnihilationSpell>(), (int)imbue.Item.ArcaneOdyssey().owner.GetTotalDamage(imbue.Item.DamageType).ApplyTo(imbue.Item.damage), 0f, player.whoAmI, imbue, imbue.Imbue, true);
		}
	}
}
