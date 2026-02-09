using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;

namespace System.Web.Caching
{
	// Token: 0x02000894 RID: 2196
	internal class SRefMultiple
	{
		// Token: 0x0600671E RID: 26398 RVA: 0x0016BEC1 File Offset: 0x0016A0C1
		internal void AddSRefTarget(object o)
		{
			this._srefs.Add(new SRef(o));
		}

		// Token: 0x17001CC9 RID: 7369
		// (get) Token: 0x0600671F RID: 26399 RVA: 0x0016BED4 File Offset: 0x0016A0D4
		internal long ApproximateSize
		{
			[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
			get
			{
				return this._srefs.Sum((SRef s) => s.ApproximateSize);
			}
		}

		// Token: 0x06006720 RID: 26400 RVA: 0x0016BF00 File Offset: 0x0016A100
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		internal void Dispose()
		{
			foreach (SRef sref in this._srefs)
			{
				sref.Dispose();
			}
		}

		// Token: 0x0400353F RID: 13631
		private List<SRef> _srefs = new List<SRef>();
	}
}
