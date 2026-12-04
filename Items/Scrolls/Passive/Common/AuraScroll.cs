using ArcaneOdyssey.Items.Base;
using ArcaneOdyssey.Skills.Base;
using ArcaneOdyssey.Skills.Passive.Common;

namespace ArcaneOdyssey.Items.Scrolls.Passive.Common
{
	public class AuraScroll : CommonScroll
	{
		//public override bool CanHaveRelic => true;
		public override bool CanHaveFS => true;
		public override bool CanHaveMagic => true;

		public override ModSkill Skill => ModContent.GetInstance<AuraSkill>();

		public override bool MetConditions() => NPC.downedBoss3;
	}

	public enum AuraMode
	{
		Resistance,
		Power,
		Destruction
	}
}
