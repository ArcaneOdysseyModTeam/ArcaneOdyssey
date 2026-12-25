namespace ArcaneOdyssey.Dusts
{
	public class Impact : ModDust
	{
		public override void OnSpawn(Dust dust)
		{
			dust.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
			dust.noGravity = true;

			dust.frame = Texture2D.Frame(1, 3, 0, Main.rand.Next(3));
			dust.rotation = MathHelper.PiOver2 * Main.rand.Next(4);
			dust.noGravity = true;
			dust.customData = 0;
		}

		public override void Load()
		{
			On_Dust.NewDustPerfect += ImpactDustScaler;
		}

		private static Dust ImpactDustScaler(On_Dust.orig_NewDustPerfect orig, Vector2 Position, int Type, Vector2? Velocity, int Alpha, Color newColor, float Scale)
		{
			var dust = orig(Position, Type, Velocity, Alpha, newColor, Scale);
			if (Type == ModContent.DustType<Impact>())
			{
				dust.scale = Scale;
			}
			return dust;
		}

		public override bool PreDraw(Dust dust)
		{
			var colour = (dust.color == default ? Lighting.GetSubLight(dust.position).ToColour() : dust.color) * (1f - (dust.alpha / 255f));
			Main.EntitySpriteDraw(Texture2D.Value, dust.position - Main.screenPosition, dust.frame, colour, dust.rotation, dust.frame.Size() / 2f, dust.scale, SpriteEffects.None);
			return false;
		}

		public override bool Update(Dust dust)
		{
			dust.customData = (int)dust.customData + 1;
			if ((int)dust.customData % 10 == 0)
			{
				var frame = dust.frame.Y / dust.frame.Height;
				if (++frame >= 3)
				{
					frame = 0;
				}
				dust.frame = Texture2D.Frame(1, 3, 0, frame);
			}

			dust.alpha += 255 / 60;
			if (dust.alpha >= 255)
			{
				dust.active = false;
			}
			return false;
		}
	}
}
