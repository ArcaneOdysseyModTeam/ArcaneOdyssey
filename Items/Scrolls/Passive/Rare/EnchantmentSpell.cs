using ArcaneOdyssey.Items.Base;
using ArcaneOdyssey.Skills.Base;
using ArcaneOdyssey.Skills.Passive.Rare;

namespace ArcaneOdyssey.Items.Scrolls.Passive.Rare
{
	public class EnchantmentSpell : RareScroll
	{
		public override bool MetConditions() => Main.netMode != NetmodeID.SinglePlayer;
		public override bool CanHaveMagic => true;
		public override ModSkill Skill => ModContent.GetInstance<EnchantmentSkill>();
	}
}
