using ArcaneOdyssey.Items.Base;
using ArcaneOdyssey.Skills.Attacks.Rare;
using ArcaneOdyssey.Skills.Base;

namespace ArcaneOdyssey.Items.Scrolls.Attacks.Rare
{
	public class AxeTechnique : RareScroll
	{
		public override bool CanHaveFS => true;

		public override ModSkill Skill => ModContent.GetInstance<AxeSkill>();
	}
}
