using System;
using System.Collections;

namespace System.Web.Hosting
{
	// Token: 0x020007D2 RID: 2002
	internal class MapPathBasedVirtualPathCollection : MarshalByRefObject, IEnumerable
	{
		// Token: 0x0600601A RID: 24602 RVA: 0x0014BE37 File Offset: 0x0014A037
		internal MapPathBasedVirtualPathCollection(VirtualPath virtualPath, RequestedEntryType requestedEntryType)
		{
			this._virtualPath = virtualPath;
			this._requestedEntryType = requestedEntryType;
		}

		// Token: 0x0600601B RID: 24603 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x0600601C RID: 24604 RVA: 0x0014BE4D File Offset: 0x0014A04D
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new MapPathBasedVirtualPathEnumerator(this._virtualPath, this._requestedEntryType);
		}

		// Token: 0x04003239 RID: 12857
		private VirtualPath _virtualPath;

		// Token: 0x0400323A RID: 12858
		private RequestedEntryType _requestedEntryType;
	}
}
