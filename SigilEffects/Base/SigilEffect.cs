using ArcaneOdyssey.Imbues;

namespace ArcaneOdyssey.SigilEffects.Base
{
	public abstract class SigilEffect : ModTexturedType, ILocalizedModType
	{
		public int Type { get; private set; }

		public virtual string LocalizationCategory => "SigilEffects";

		public virtual LocalizedText DisplayName => this.GetLocalization("DisplayName", PrettyPrintName);

		public virtual LocalizedText Description => this.GetLocalization("Description");

		public Asset<Texture2D> SigilSprite { get; private set; }

		public virtual Color Colour => Color.White;

		internal static int count;

		protected sealed override void Register()
		{
			ModTypeLookup<SigilEffect>.Register(this);
			if (ModContent.RequestIfExists<Texture2D>(Texture, out var sprite))
			{
				SigilSprite = sprite;
			}
			else
			{
				SigilSprite = ModContent.Request<Texture2D>(AOUtils.GetTexture<WarriorSigil>());
			}
			Type = count++;
		}

		public sealed override void SetupContent()
		{
			_ = DisplayName;
			_ = Description;
			SetStaticDefaults();
		}

		public void ModifyWeaponStats(Player player, Item item, ref StatModifier damage, ref float speed, ref float size)
		{
			ModifyWeaponSpeed(player, item, ref speed);
			ModifyWeaponSize(player, item, ref size);
			ModifyWeaponDamage(player, item, ref damage);
		}

		public virtual void ModifyWeaponSpeed(Player player, Item item, ref float speed) { }
		public virtual void ModifyWeaponSize(Player player, Item item, ref float size) { }
		public virtual void ModifyWeaponDamage(Player player, Item item, ref StatModifier damage) { }

		public virtual void ModifyDebuff(Player player, Item item, ref Debuff? debuff) { }

		public virtual void OnHit(Player player, Entity source, NPC target, int damage) { }
	}
}
