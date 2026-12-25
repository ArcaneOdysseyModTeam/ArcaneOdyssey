using ArcaneOdyssey.Items.Base;
using ArcaneOdyssey.Skills.Attacks.Rare;
using ArcaneOdyssey.Skills.Base;

namespace ArcaneOdyssey.Items.Scrolls.Attacks.Rare
{
	public class CrescendoTechnique : RareScroll
	{
		public override bool MetConditions() => NPC.downedMechBossAny;
		public override bool CanHaveFS => true;
		public override ModSkill Skill => ModContent.GetInstance<CrescendoSkill>();
	}
}
