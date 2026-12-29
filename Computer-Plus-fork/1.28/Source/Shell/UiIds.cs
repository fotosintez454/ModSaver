using System.Collections.Generic;

namespace Windoll98
{
	public static class UiIds
	{
		private static readonly Dictionary<string, string[]> cache =
			new Dictionary<string, string[]>();

		public static string Get(string prefix, int index)
		{
			if (index < 0)
			{
				return prefix;
			}

			string[] slots;
			if (!cache.TryGetValue(prefix, out slots))
			{
				slots = new string[Capacity(index)];
				cache[prefix] = slots;
			}
			else if (slots.Length <= index)
			{
				string[] grown = new string[Capacity(index)];
				for (int i = 0; i < slots.Length; i++)
				{
					grown[i] = slots[i];
				}

				slots = grown;
				cache[prefix] = slots;
			}

			if (slots[index] == null)
			{
				slots[index] = prefix + index;
			}

			return slots[index];
		}

		private static int Capacity(int index)
		{
			int size = 16;
			while (size <= index)
			{
				size *= 2;
			}

			return size;
		}
	}
}
