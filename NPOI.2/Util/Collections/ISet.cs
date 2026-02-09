using System;
using System.Collections;

namespace NPOI.Util.Collections
{
	// Token: 0x02000345 RID: 837
	public interface ISet : ICollection, IEnumerable
	{
		// Token: 0x06001F88 RID: 8072
		void Add(object o);

		// Token: 0x06001F89 RID: 8073
		bool Contains(object o);

		// Token: 0x06001F8A RID: 8074
		void Remove(object o);
	}
}
