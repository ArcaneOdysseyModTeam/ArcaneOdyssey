using ArcaneOdyssey.Items.Base;
using ArcaneOdyssey.Skills.Attacks.Common;
using ArcaneOdyssey.Skills.Base;

namespace ArcaneOdyssey.Items.Scrolls.Attacks.Common
{
	public class EffervescenceRite : CommonScroll
	{
		public override bool MetConditions() => AOUtils.BossesKilled > 0;
		public override bool CanHaveRelic => true;

		public override ModSkill Skill => ModContent.GetInstance<EffervescenceSkill>();
	}
}
