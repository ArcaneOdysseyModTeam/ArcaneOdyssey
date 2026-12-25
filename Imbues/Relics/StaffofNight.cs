using ArcaneOdyssey.Imbues.Magic.Normal;
using ArcaneOdyssey.Skills.Attacks.Generic;
using ArcaneOdyssey.Skills.Base;
using Terraria.Audio;


namespace ArcaneOdyssey.Imbues.Relics
{
	[LegacyName("NyxStaff")]
	public class StaffofNight : SpiritEnergy
	{
		public override int Value => 700;
		public override SoundStyle? ImbueSound => SoundID.Item8;
		public override Color ImbueColour => Color.Purple;
		public override float ImbueDamage => .9f;
		public override float ImbueSize => 1.1f;
		public override float ImbueSpeed => 1.1f;

		public override AttackSkill DefaultAttack => ModContent.GetInstance<SpiritBeamSkill>();

		public override SynergyEffects Effects => AOUtils.CopyDamageSynergiesFromImbue<ShadowMagic>();

		public override void SetStaticDefaults()
		{
			base.SetStaticDefaults();
			Item.staff[Type] = true;
		}
	}
}
