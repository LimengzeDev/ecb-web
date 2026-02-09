using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.UI
{
	// Token: 0x020002CE RID: 718
	internal static class OrderedDictionaryStateHelper
	{
		// Token: 0x0600205B RID: 8283 RVA: 0x00067E28 File Offset: 0x00066028
		public static void LoadViewState(IOrderedDictionary dictionary, ArrayList state)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			if (state != null)
			{
				for (int i = 0; i < state.Count; i++)
				{
					Pair pair = (Pair)state[i];
					dictionary.Add(pair.First, pair.Second);
				}
			}
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x00067E84 File Offset: 0x00066084
		public static ArrayList SaveViewState(IOrderedDictionary dictionary)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			ArrayList arrayList = new ArrayList(dictionary.Count);
			foreach (object obj in dictionary)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				arrayList.Add(new Pair(dictionaryEntry.Key, dictionaryEntry.Value));
			}
			return arrayList;
		}
	}
}
