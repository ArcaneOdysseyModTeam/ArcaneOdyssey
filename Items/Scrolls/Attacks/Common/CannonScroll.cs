using ArcaneOdyssey.Items.Base;
using ArcaneOdyssey.Skills.Attacks.Common;
using ArcaneOdyssey.Skills.Base;

namespace ArcaneOdyssey.Items.Scrolls.Attacks.Common
{
	public class CannonScroll : CommonScroll
	{
		public override bool MetConditions() => AOUtils.BossesKilled > 0;
		public override bool CanHaveMagic => true;

		public override ModSkill Skill => ModContent.GetInstance<CannonSkill>();
	}
}
