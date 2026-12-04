using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Scrolls.Mobility.Common;
using ArcaneOdyssey.Skills.Base;

namespace ArcaneOdyssey.Skills.Mobility.Common
{
	public class LeapSkill : ModSkill
	{
		public override SkillType SkillSlot => SkillType.Mobility;

		public override void Activate(Player player, Imbuable imbue)
		{
			player.GetJumpState<LeapAirStep>().Enable();
		}

		public override int Scroll => ModContent.ItemType<LeapScroll>();
	}
}
