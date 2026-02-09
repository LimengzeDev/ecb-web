using System;

namespace System.Collections.Specialized
{
	// Token: 0x020003AB RID: 939
	public interface IOrderedDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x170008DC RID: 2268
		object this[int index]
		{
			get;
			set;
		}

		// Token: 0x06002309 RID: 8969
		IDictionaryEnumerator GetEnumerator();

		// Token: 0x0600230A RID: 8970
		void Insert(int index, object key, object value);

		// Token: 0x0600230B RID: 8971
		void RemoveAt(int index);
	}
}
