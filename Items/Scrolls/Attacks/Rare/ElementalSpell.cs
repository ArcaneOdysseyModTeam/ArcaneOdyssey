using ArcaneOdyssey.Items.Base;
using ArcaneOdyssey.Skills.Attacks.Rare;
using ArcaneOdyssey.Skills.Base;

namespace ArcaneOdyssey.Items.Scrolls.Attacks.Rare
{
	public class ElementalSpell : RareScroll
	{
		public override bool CanHaveMagic => true;
		public override ModSkill Skill => ModContent.GetInstance<ElementalSkill>();
	}
}
