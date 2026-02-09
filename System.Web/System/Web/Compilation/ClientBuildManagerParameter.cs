using System;
using System.Collections.Generic;

namespace System.Web.Compilation
{
	// Token: 0x02000828 RID: 2088
	[Serializable]
	public class ClientBuildManagerParameter
	{
		// Token: 0x17001C2C RID: 7212
		// (get) Token: 0x060063B3 RID: 25523 RVA: 0x0015D524 File Offset: 0x0015B724
		public List<string> ExcludedVirtualPaths
		{
			get
			{
				if (this._excludedVirtualPaths == null)
				{
					this._excludedVirtualPaths = new List<string>();
				}
				return this._excludedVirtualPaths;
			}
		}

		// Token: 0x17001C2D RID: 7213
		// (get) Token: 0x060063B4 RID: 25524 RVA: 0x0015D53F File Offset: 0x0015B73F
		// (set) Token: 0x060063B5 RID: 25525 RVA: 0x0015D547 File Offset: 0x0015B747
		public PrecompilationFlags PrecompilationFlags
		{
			get
			{
				return this._precompilationFlags;
			}
			set
			{
				this._precompilationFlags = value;
			}
		}

		// Token: 0x17001C2E RID: 7214
		// (get) Token: 0x060063B6 RID: 25526 RVA: 0x0015D550 File Offset: 0x0015B750
		// (set) Token: 0x060063B7 RID: 25527 RVA: 0x0015D558 File Offset: 0x0015B758
		public string StrongNameKeyFile
		{
			get
			{
				return this._strongNameKeyFile;
			}
			set
			{
				this._strongNameKeyFile = value;
			}
		}

		// Token: 0x17001C2F RID: 7215
		// (get) Token: 0x060063B8 RID: 25528 RVA: 0x0015D561 File Offset: 0x0015B761
		// (set) Token: 0x060063B9 RID: 25529 RVA: 0x0015D569 File Offset: 0x0015B769
		public string StrongNameKeyContainer
		{
			get
			{
				return this._strongNameKeyContainer;
			}
			set
			{
				this._strongNameKeyContainer = value;
			}
		}

		// Token: 0x040033A0 RID: 13216
		private string _strongNameKeyFile;

		// Token: 0x040033A1 RID: 13217
		private string _strongNameKeyContainer;

		// Token: 0x040033A2 RID: 13218
		private PrecompilationFlags _precompilationFlags;

		// Token: 0x040033A3 RID: 13219
		private List<string> _excludedVirtualPaths;
	}
}
