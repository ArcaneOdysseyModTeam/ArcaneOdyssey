using ArcaneOdyssey.Buffs.MagicMarks;
using ArcaneOdyssey.Buffs.Stuns;
using ArcaneOdyssey.Imbues.Magic.Normal;
using ArcaneOdyssey.Skills.Attacks.Generic;
using ArcaneOdyssey.Skills.Base;
using Terraria.Audio;

namespace ArcaneOdyssey.Imbues.Relics
{
	public class EmberStaff : SpiritEnergy
	{
		public override int Value => 700;
		public override bool CanBeWet => false;
		public override SoundStyle? ImbueSound => SoundID.Item20;
		public override Color ImbueColour => new(252, 107, 3);
		public override float ImbueDamage => .95f;
		public override float ImbueSize => 1.1f;
		public override float ImbueSpeed => 1f;
		public override Combo[] CombinedDebuffs => [Combo.Create<CharredEffect, Petrified>()];
		public override SynergyEffects Effects => AOUtils.CopyDamageSynergiesFromImbue<FireMagic>();

		public override AttackSkill DefaultAttack => ModContent.GetInstance<FloganymaiSkill>();

		public override void SetStaticDefaults()
		{
			base.SetStaticDefaults();
			Item.staff[Type] = true;
			ArcaneOdysseyMod.Sets.cold[Type] = false;
		}
	}
}
