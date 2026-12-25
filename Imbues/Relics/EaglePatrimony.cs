using ArcaneOdyssey.Buffs.MagicMarks;
using ArcaneOdyssey.Buffs.Stuns;
using ArcaneOdyssey.Dusts;
using ArcaneOdyssey.GodSouls;
using ArcaneOdyssey.Imbues.Magic.Normal;
using ArcaneOdyssey.Skills.Attacks.Generic;
using ArcaneOdyssey.Skills.Base;
using Terraria.Audio;

namespace ArcaneOdyssey.Imbues.Relics
{
	public class EaglePatrimony : SpiritEnergy
	{
		public override float UnstableSize => 1.2f;
		public override float UnstableSpeed => .9f;
		public override int UnstableDrawback => 2;

		public override float SynergyDamage => 1.15f;
		public override float SynergySize => .8f;
		public override float SynergySpeed => 1.2f;

		public override AttackSkill DefaultAttack => ModContent.GetInstance<AstrapikisSkill>();

		public override byte[] SoulSynergies => [AOUtils.GodSoulType<AthenaSoul>()];
		public override byte[] UnstableSouls => [AOUtils.GodSoulType<PoseidonSoul>()];


		public override Color ImbueColour => SpiritColour with { A = 255, G = (byte)(SpiritColour.G * 1.1f), B = (byte)(SpiritColour.B * .9f) };

		public override SoundStyle? ImbueSound => SoundID.DD2_LightningBugZap with { Volume = 2.25f };

		public override Combo[] CombinedDebuffs => [Combo.Create<Soaked, Paralyzed>()];

		public override Debuff[] ImbueDebuffs => [Debuff.Create<Paralyzed>(60, 33)];


		public override SynergyEffects Effects => AOUtils.CopyDamageSynergiesFromImbue<LightningMagic>();

		public override int DustType => ModContent.DustType<SpiritTentacle>();
	}
}
