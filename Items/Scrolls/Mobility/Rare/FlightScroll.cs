using ArcaneOdyssey.Items.Base;
using ArcaneOdyssey.Skills.Base;
using ArcaneOdyssey.Skills.Mobility.Rare;

namespace ArcaneOdyssey.Items.Scrolls.Mobility.Rare
{
	public class FlightScroll : RareScroll
	{
		public override bool CanHaveMagic => true;
		public override bool CanHaveRelic => true;
		public override ModSkill Skill => ModContent.GetInstance<FlightSkill>();
	}
}
