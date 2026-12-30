using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Skills.Base;
using System.Collections.Generic;

namespace ArcaneOdyssey.Imbues
{
	public class WarriorSigil : Imbuable
	{
		public override float ScrollSpeed => 1f;

		public override float ScrollSize => 1f;

		public override float ScrollDamage => 1f;

		public override Color ImbueColour => Color.White;

		public override float ImbueDamage => 1f;
		public override float ImbueSpeed => 1f;
		public override float ImbueSize => 1f;

		public override Imbuable Imbue { get => null; set { } }

		public override bool CanHaveSkill(ModSkill skill) => false;

		public override bool CanUseItem(Player player) => false;

		public override void SetStaticDefaults()
		{
			base.SetStaticDefaults();
			this.GetLocalization("InactiveNotice", () => "Inactive due to the presence of an imbue");
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips)
		{
			base.ModifyTooltips(tooltips);
			if (Main.LocalPlayer.HasTypeInInventory<Imbuable>(e => e is not WarriorSigil))
				tooltips.AddTooltip(new(Mod, "InactiveNotice", this.GetLocalizedValue("InactiveNotice")), Color.Yellow);
		}
	}
}
