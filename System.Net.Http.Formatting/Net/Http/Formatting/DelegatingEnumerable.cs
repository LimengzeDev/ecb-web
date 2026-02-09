using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	// Token: 0x02000035 RID: 53
	public sealed class DelegatingEnumerable<T> : IEnumerable<T>, IEnumerable
	{
		// Token: 0x060001BA RID: 442 RVA: 0x00007AE4 File Offset: 0x00005CE4
		public DelegatingEnumerable()
		{
			this._source = Enumerable.Empty<T>();
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00007AF7 File Offset: 0x00005CF7
		public DelegatingEnumerable(IEnumerable<T> source)
		{
			if (source == null)
			{
				throw Error.ArgumentNull("source");
			}
			this._source = source;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00007B14 File Offset: 0x00005D14
		public IEnumerator<T> GetEnumerator()
		{
			return this._source.GetEnumerator();
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00007B21 File Offset: 0x00005D21
		public void Add(object item)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00007B28 File Offset: 0x00005D28
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._source.GetEnumerator();
		}

		// Token: 0x0400007E RID: 126
		private IEnumerable<T> _source;
	}
}
