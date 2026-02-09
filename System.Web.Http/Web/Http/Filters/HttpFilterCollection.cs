using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.Http.Filters
{
	// Token: 0x02000057 RID: 87
	public class HttpFilterCollection : IEnumerable<FilterInfo>, IEnumerable
	{
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001FE RID: 510 RVA: 0x00009044 File Offset: 0x00007244
		public int Count
		{
			get
			{
				return this._filters.Count;
			}
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00009051 File Offset: 0x00007251
		public void Add(IFilter filter)
		{
			if (filter == null)
			{
				throw Error.ArgumentNull("filter");
			}
			this.AddInternal(new FilterInfo(filter, FilterScope.Global));
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000906E File Offset: 0x0000726E
		private void AddInternal(FilterInfo filter)
		{
			this._filters.Add(filter);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000907C File Offset: 0x0000727C
		public void Clear()
		{
			this._filters.Clear();
		}

		// Token: 0x06000202 RID: 514 RVA: 0x000090A4 File Offset: 0x000072A4
		public bool Contains(IFilter filter)
		{
			return this._filters.Any((FilterInfo f) => f.Instance == filter);
		}

		// Token: 0x06000203 RID: 515 RVA: 0x000090D5 File Offset: 0x000072D5
		public IEnumerator<FilterInfo> GetEnumerator()
		{
			return this._filters.GetEnumerator();
		}

		// Token: 0x06000204 RID: 516 RVA: 0x000090E7 File Offset: 0x000072E7
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00009108 File Offset: 0x00007308
		public void Remove(IFilter filter)
		{
			this._filters.RemoveAll((FilterInfo f) => f.Instance == filter);
		}

		// Token: 0x0400008E RID: 142
		private readonly List<FilterInfo> _filters = new List<FilterInfo>();
	}
}
