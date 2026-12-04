using ArcaneOdyssey.Items.Base;
using ArcaneOdyssey.Skills.Attacks.Common;
using ArcaneOdyssey.Skills.Base;

namespace ArcaneOdyssey.Items.Scrolls.Attacks.Common
{
	public class BarrageSpell : CommonScroll
	{
		public override bool MetConditions() => NPC.downedBoss2;
		public override bool CanHaveMagic => true;

		public override ModSkill Skill => ModContent.GetInstance<BarrageSkill>();
	}
}
