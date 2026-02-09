using System;
using System.Web.Util;

namespace System.Web
{
	// Token: 0x020000E3 RID: 227
	internal class PartitionInfo : IDisposable, IPartitionInfo
	{
		// Token: 0x06000E3B RID: 3643 RVA: 0x00028838 File Offset: 0x00026A38
		internal PartitionInfo(ResourcePool rpool)
		{
			this._rpool = rpool;
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x00028847 File Offset: 0x00026A47
		internal object RetrieveResource()
		{
			return this._rpool.RetrieveResource();
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x00028854 File Offset: 0x00026A54
		internal void StoreResource(IDisposable o)
		{
			this._rpool.StoreResource(o);
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06000E3E RID: 3646 RVA: 0x00028862 File Offset: 0x00026A62
		protected virtual string TracingPartitionString
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x00028869 File Offset: 0x00026A69
		string IPartitionInfo.GetTracingPartitionString()
		{
			return this.TracingPartitionString;
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x00028874 File Offset: 0x00026A74
		public void Dispose()
		{
			if (this._rpool == null)
			{
				return;
			}
			lock (this)
			{
				if (this._rpool != null)
				{
					this._rpool.Dispose();
					this._rpool = null;
				}
			}
		}

		// Token: 0x04000557 RID: 1367
		private ResourcePool _rpool;
	}
}
