using System;
using System.Collections;
using System.Collections.Generic;

namespace Google.ProtocolBuffers.Collections
{
	// Token: 0x02000017 RID: 23
	public interface IPopsicleList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
	{
		// Token: 0x06000109 RID: 265
		void Add(IEnumerable<T> collection);
	}
}
