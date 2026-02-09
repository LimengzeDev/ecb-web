using System;

namespace System.Web.Hosting
{
	// Token: 0x020007DE RID: 2014
	public class AppDomainInfo : IAppDomainInfo
	{
		// Token: 0x0600604E RID: 24654 RVA: 0x0014C50F File Offset: 0x0014A70F
		internal AppDomainInfo(string id, string vpath, string physPath, int siteId, bool isIdle)
		{
			this._id = id;
			this._virtualPath = vpath;
			this._physicalPath = physPath;
			this._siteId = siteId;
			this._isIdle = isIdle;
		}

		// Token: 0x0600604F RID: 24655 RVA: 0x0014C53C File Offset: 0x0014A73C
		public string GetId()
		{
			return this._id;
		}

		// Token: 0x06006050 RID: 24656 RVA: 0x0014C544 File Offset: 0x0014A744
		public string GetVirtualPath()
		{
			return this._virtualPath;
		}

		// Token: 0x06006051 RID: 24657 RVA: 0x0014C54C File Offset: 0x0014A74C
		public string GetPhysicalPath()
		{
			return this._physicalPath;
		}

		// Token: 0x06006052 RID: 24658 RVA: 0x0014C554 File Offset: 0x0014A754
		public int GetSiteId()
		{
			return this._siteId;
		}

		// Token: 0x06006053 RID: 24659 RVA: 0x0014C55C File Offset: 0x0014A75C
		public bool IsIdle()
		{
			return this._isIdle;
		}

		// Token: 0x04003247 RID: 12871
		private string _id;

		// Token: 0x04003248 RID: 12872
		private string _virtualPath;

		// Token: 0x04003249 RID: 12873
		private string _physicalPath;

		// Token: 0x0400324A RID: 12874
		private int _siteId;

		// Token: 0x0400324B RID: 12875
		private bool _isIdle;
	}
}
