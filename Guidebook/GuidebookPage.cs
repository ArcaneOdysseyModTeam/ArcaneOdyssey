using System.Collections.Generic;
using System.Linq;

namespace ArcaneOdyssey.Guidebook
{
	public abstract class GuidebookPage : ModTexturedType, ILocalizedModType
	{
		/// <summary>
		/// use <seealso cref="Before{T}"/> or <seealso cref="After{T}"/>
		/// </summary>
		public abstract ushort PageNum { get; }


		/// <summary>
		/// The optional image that comes with this page
		/// </summary>
		public Asset<Texture2D> Image;

		/// <summary>
		/// Whether this page is obtainable from finding Athena pages, rather than any specific condition
		/// </summary>
		public ref bool AthenaPage => ref GuidebookSystem.Sets.AthenaPage[PageNum];

		/// <inheritdoc/>
		protected sealed override void Register()
		{
			ModTypeLookup<GuidebookPage>.Register(this);
			GuidebookSystem.PageCount++;
			ModContent.RequestIfExists(Texture, out Image, AssetRequestMode.ImmediateLoad);
		}

		/// <inheritdoc/>
		public sealed override void SetupContent()
		{
			GuidebookSystem.AllPages[PageNum] = this;
			_ = DisplayName; // forces these to generate if they don't exist
			_ = Description;
			SetStaticDefaults();
		}

		internal static Dictionary<string, ushort> PagesOrdered = [];

		public virtual LocalizedText Description => this.GetLocalization("Text");

		public virtual LocalizedText DisplayName => this.GetLocalization("DisplayName", PrettyPrintName);

		/// <inheritdoc/>
		public virtual string LocalizationCategory => "Guidebook";

		/// <summary>
		/// Allows you to set conditions for unlocking pages
		/// <para/>Called every frame, so don't do too much here
		/// </summary>
		/// <param name="player">The local player</param>
		/// <returns>Whether the page should be unlocked</returns>
		public virtual bool MetConditions(Player player) => false;

		/// <summary>
		/// Gets a guidebook page by page number
		/// </summary>
		/// <param name="page"></param>
		/// <returns></returns>
		public static GuidebookPage Get(int page)
		{
			var pages = ModContent.GetContent<GuidebookPage>();
			return pages.ToList().Find(e => e.PageNum == page);
		}

		/// <summary>
		/// Gets a guidebook page by FullName
		/// </summary>
		/// <param name="page"></param>
		/// <returns></returns>
		public static GuidebookPage Get(string page)
		{
			var pages = ModContent.GetContent<GuidebookPage>();
			return pages.ToList().Find(e => e.FullName == page);
		}

		/// <summary>
		/// Gets the page number before the provided page
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		public ushort Before<T>() where T : GuidebookPage
		{
			var inst = ModContent.GetInstance<T>();
			if (!PagesOrdered.ContainsKey(FullName))
			{
				if (PagesOrdered.TryGetValue(inst.FullName, out var value))
				{
					PagesOrdered[FullName] = value;
				}
				else
				{
					PagesOrdered[FullName] = inst.PageNum;
				}
				var keys = PagesOrdered.Keys;
				foreach (var val in keys)
				{
					if (PagesOrdered[val] >= PagesOrdered[FullName] && val != FullName)
					{
						PagesOrdered[val]++;
					}
				}
			}
			return PagesOrdered[FullName];
		}

		/// <summary>
		/// Gets the page number after the provided page
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		public ushort After<T>() where T : GuidebookPage
		{
			if (!PagesOrdered.ContainsKey(FullName))
			{
				var inst = ModContent.GetInstance<T>();
				if (PagesOrdered.TryGetValue(inst.FullName, out var value))
				{
					PagesOrdered[FullName] = (ushort)(value + 1);
				}
				else
				{
					PagesOrdered[FullName] = (ushort)(inst.PageNum + 1);
				}
				var keys = PagesOrdered.Keys;
				foreach (var val in keys)
				{
					if (PagesOrdered[val] >= PagesOrdered[FullName] && val != FullName)
					{
						PagesOrdered[val]++;
					}
				}
			}
			return PagesOrdered[FullName];
		}
	}
}
