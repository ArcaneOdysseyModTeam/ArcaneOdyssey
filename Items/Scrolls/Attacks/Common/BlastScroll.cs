using ArcaneOdyssey.Items.Base;
using ArcaneOdyssey.Skills.Attacks.Common;
using ArcaneOdyssey.Skills.Base;

namespace ArcaneOdyssey.Items.Scrolls.Attacks.Common
{
	public class BlastScroll : CommonScroll
	{
		public override bool CanHaveRelic => true;

		public override ModSkill Skill => ModContent.GetInstance<SpiritBlastSkill>();
	}
}
