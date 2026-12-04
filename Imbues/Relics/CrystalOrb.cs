using ArcaneOdyssey.Imbues.Magic.Normal;
using ArcaneOdyssey.Skills.Attacks.Generic;
using ArcaneOdyssey.Skills.Base;
using Terraria.Audio;

namespace ArcaneOdyssey.Imbues.Relics
{
	public class CrystalOrb : SpiritEnergy
	{
		public override AttackSkill DefaultAttack => ModContent.GetInstance<SpiritCloneSkill>();

		public override Color ImbueColour => new(255, 255, 0, 255);
		public override SoundStyle? ImbueSound => SoundID.Item9;
		public override float ImbueSpeed => 1.2f;
		public override float ImbueSize => 1f;
		public override float ImbueDamage => 0.9f;
		public override int Value => 700;

		public override SynergyEffects Effects => AOUtils.CopyDamageSynergiesFromImbue<LightMagic>();

		public override void SetDefaults()
		{
			base.SetDefaults();
			Item.width = Item.height = 32;
			Item.noUseGraphic = false;
			Item.holdStyle = ItemHoldStyleID.HoldGolfClub;
			Item.scale = .5f;
			Item.useStyle = ItemUseStyleID.Swing;
		}
	}
}
