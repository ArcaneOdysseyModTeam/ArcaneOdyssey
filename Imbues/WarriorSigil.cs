using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Skills.Base;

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

		protected override void BaseConeEffects(Vector2 coneCenter, float coneLength, float coneRotation, float maximumAngle = 0)
		{
			// none
		}

		public override bool CanHaveSkill(ModSkill skill) => false;

		public override void UseAnimation(Player player)
		{
			if (player.AltUse())
			{
				if (player.HasTypeInInventory<Imbuable>(out var what,e => e is not WarriorSigil))
				{
					Main.NewText($"Cannot use other imbues with the {DisplayName}");
					return;
				}
				base.UseAnimation(player);
			}
		}
	}
}
