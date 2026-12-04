using ArcaneOdyssey.Items.Base;
using ArcaneOdyssey.Skills.Attacks.Rare;
using ArcaneOdyssey.Skills.Base;

namespace ArcaneOdyssey.Items.Scrolls.Attacks.Rare
{
	public class MeteorScroll : RareScroll
	{
		public override bool MetConditions() => NPC.downedPlantBoss;

		public override bool CanHaveMagic => true;

		public override ModSkill Skill => ModContent.GetInstance<MeteorSkill>();
	}
}
