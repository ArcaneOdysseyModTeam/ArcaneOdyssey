using ArcaneOdyssey.Buffs.DOT;
using ArcaneOdyssey.Imbues.Magic.Normal;
using ArcaneOdyssey.SigilEffects.Base;
using Terraria.GameContent;

namespace ArcaneOdyssey.SigilEffects
{
	public class JaggedRust : SigilEffect
	{
		public override string Texture => AOUtils.GetTexture<WaterMagic>();
		public override Color Colour => ChildSafety.Disabled ? Color.Red : Color.White;

		public override void ModifyDebuff(Player player, Item item, ref Debuff? debuff)
		{
			if (debuff.HasValue)
			{
				debuff = new(ModContent.BuffType<HeavyBleed>(), debuff.Value.debuffDuration);
			}
			else
			{
				debuff = new(ModContent.BuffType<HeavyBleed>());
			}
		}
	}
}
