using System;
using System.IO;

namespace System.Web.Hosting
{
	// Token: 0x020007EC RID: 2028
	public abstract class VirtualFile : VirtualFileBase
	{
		// Token: 0x060060E0 RID: 24800 RVA: 0x0014E0BF File Offset: 0x0014C2BF
		protected VirtualFile(string virtualPath)
		{
			this._virtualPath = System.Web.VirtualPath.Create(virtualPath);
		}

		// Token: 0x17001B8C RID: 7052
		// (get) Token: 0x060060E1 RID: 24801 RVA: 0x0000782E File Offset: 0x00005A2E
		public override bool IsDirectory
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060060E2 RID: 24802
		public abstract Stream Open();
	}
}
