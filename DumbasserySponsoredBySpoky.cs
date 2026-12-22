using ArcaneOdyssey.MagicVariants.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArcaneOdyssey;

public static class ListExtensorThingies
{
	/// <summary>
	/// The tube
	/// </summary>
	/// <typeparam name="T"></typeparam>
	/// <param name="list"></param>
	/// <returns></returns>
	public static string TheTube<T>(this List<T> list)
	{
		string tube = "";
		for (int i = 0; i < list.Count; i++) tube += i < list.Count - 1 ? $"{list[i]}, " : $"{list[i]}";
		return tube;
	}

	/// <summary>
	/// <inheritdoc cref="TheTube{T}(List{T})"/>, but the <see cref="MagicVariant"/>
	/// </summary>
	/// <param name="list"></param>
	/// <returns></returns>
	public static string TheTube(this List<MagicVariant> list)
	{
		string tube = "";
		for (int i = 0; i < list.Count; i++) tube += i < list.Count - 1 ? $"{list[i].Name}, " : $"{list[i].Name}";
		return tube;
	}
}
