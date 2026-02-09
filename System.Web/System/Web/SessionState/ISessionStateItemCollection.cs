using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.SessionState
{
	// Token: 0x0200012F RID: 303
	public interface ISessionStateItemCollection : ICollection, IEnumerable
	{
		// Token: 0x170005B8 RID: 1464
		object this[string name]
		{
			get;
			set;
		}

		// Token: 0x170005B9 RID: 1465
		object this[int index]
		{
			get;
			set;
		}

		// Token: 0x06001235 RID: 4661
		void Remove(string name);

		// Token: 0x06001236 RID: 4662
		void RemoveAt(int index);

		// Token: 0x06001237 RID: 4663
		void Clear();

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06001238 RID: 4664
		NameObjectCollectionBase.KeysCollection Keys { get; }

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06001239 RID: 4665
		// (set) Token: 0x0600123A RID: 4666
		bool Dirty { get; set; }
	}
}
