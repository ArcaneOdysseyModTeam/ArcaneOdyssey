using ArcaneOdyssey.Skills.Attacks.Generic;
using ArcaneOdyssey.Skills.Base;

namespace ArcaneOdyssey.Imbues.Base
{
	public abstract class FightingStyle : Imbuable
	{
		public override void Load()
		{
			base.Load();
			ModTypeLookup<FightingStyle>.Register(this);
		}

		public override void SetDefaults()
		{
			base.SetDefaults();
			Item.DamageType = DamageClass.Melee;
		}

		public override AttackSkill DefaultAttack => ModContent.GetInstance<StrikeSkill>();
	}
}
