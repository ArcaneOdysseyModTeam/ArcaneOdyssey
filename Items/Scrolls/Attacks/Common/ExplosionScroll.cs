using ArcaneOdyssey.Items.Base;
using ArcaneOdyssey.Skills.Attacks.Common;
using ArcaneOdyssey.Skills.Base;

namespace ArcaneOdyssey.Items.Scrolls.Attacks.Common
{
	public class ExplosionScroll : CommonScroll
	{
		public override bool CanHaveMagic => true;
		public override bool CanHaveRelic => true;

		public override ModSkill Skill => ModContent.GetInstance<ExplosionSkill>();
	}
}
