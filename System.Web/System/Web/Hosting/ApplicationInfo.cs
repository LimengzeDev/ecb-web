using System;

namespace System.Web.Hosting
{
	// Token: 0x020007A2 RID: 1954
	[Serializable]
	public sealed class ApplicationInfo
	{
		// Token: 0x06005CC2 RID: 23746 RVA: 0x001408F8 File Offset: 0x0013EAF8
		internal ApplicationInfo(string id, VirtualPath virtualPath, string physicalPath)
		{
			this._id = id;
			this._virtualPath = virtualPath;
			this._physicalPath = physicalPath;
		}

		// Token: 0x17001B10 RID: 6928
		// (get) Token: 0x06005CC3 RID: 23747 RVA: 0x00140915 File Offset: 0x0013EB15
		public string ID
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x17001B11 RID: 6929
		// (get) Token: 0x06005CC4 RID: 23748 RVA: 0x0014091D File Offset: 0x0013EB1D
		public string VirtualPath
		{
			get
			{
				return this._virtualPath.VirtualPathString;
			}
		}

		// Token: 0x17001B12 RID: 6930
		// (get) Token: 0x06005CC5 RID: 23749 RVA: 0x0014092A File Offset: 0x0013EB2A
		public string PhysicalPath
		{
			get
			{
				return this._physicalPath;
			}
		}

		// Token: 0x040030D0 RID: 12496
		private string _id;

		// Token: 0x040030D1 RID: 12497
		private VirtualPath _virtualPath;

		// Token: 0x040030D2 RID: 12498
		private string _physicalPath;
	}
}
