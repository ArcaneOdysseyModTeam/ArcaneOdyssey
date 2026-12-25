using ArcaneOdyssey.Buffs;
using ArcaneOdyssey.NPCs.Bosses;
using System;
using Terraria.DataStructures;

namespace ArcaneOdyssey.AOPlayers
{
	public partial class AOPlayer
	{
		private byte _insanity = 0;
		/// <summary>
		/// Player insanity level, use += to increase
		/// </summary>
		public byte Insanity
		{
			get
			{
				return Math.Clamp(_insanity, (byte)0, (byte)5);
			}
			set
			{
				_insanity = Math.Clamp(value, (byte)0, (byte)5);
			}
		}

		private byte _banishment = 0;
		public byte Banishment
		{
			get
			{
				return Math.Clamp(_banishment, (byte)0, (byte)5);
			}
			set
			{
				_banishment = Math.Clamp(value, (byte)0, (byte)5);
			}
		}

		public byte BronzeSealed { get; internal set; } = 0;
		public byte DarkSealed { get; internal set; } = 0;
		public byte NimbusSealed { get; internal set; } = 0;
		public byte[] AllSealed
		{
			get
			{
				return [BronzeSealed, DarkSealed, NimbusSealed];
			}
			internal set
			{
				BronzeSealed = value[0];
				DarkSealed = value[1];
				NimbusSealed = value[2];
			}
		}

		public const byte MaxSealedChests = byte.MaxValue;

		public override void UpdateDead()
		{
			BronzeSealed = 0;
			DarkSealed = 0;
			NimbusSealed = 0;
		}

		public ushort eliusArenaCounter = 0;
	}
}
