using System;
using System.Collections;

namespace System.Web.Hosting
{
	// Token: 0x020007ED RID: 2029
	public abstract class VirtualDirectory : VirtualFileBase
	{
		// Token: 0x060060E3 RID: 24803 RVA: 0x0014E0D3 File Offset: 0x0014C2D3
		protected VirtualDirectory(string virtualPath)
		{
			this._virtualPath = System.Web.VirtualPath.CreateTrailingSlash(virtualPath);
		}

		// Token: 0x17001B8D RID: 7053
		// (get) Token: 0x060060E4 RID: 24804 RVA: 0x000098C3 File Offset: 0x00007AC3
		public override bool IsDirectory
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001B8E RID: 7054
		// (get) Token: 0x060060E5 RID: 24805
		public abstract IEnumerable Directories { get; }

		// Token: 0x17001B8F RID: 7055
		// (get) Token: 0x060060E6 RID: 24806
		public abstract IEnumerable Files { get; }

		// Token: 0x17001B90 RID: 7056
		// (get) Token: 0x060060E7 RID: 24807
		public abstract IEnumerable Children { get; }
	}
}
