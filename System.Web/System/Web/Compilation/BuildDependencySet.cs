using System;
using System.Collections;

namespace System.Web.Compilation
{
	// Token: 0x02000801 RID: 2049
	public sealed class BuildDependencySet
	{
		// Token: 0x060061D1 RID: 25041 RVA: 0x00156046 File Offset: 0x00154246
		internal BuildDependencySet(BuildResult result)
		{
			this._result = result;
		}

		// Token: 0x17001BC1 RID: 7105
		// (get) Token: 0x060061D2 RID: 25042 RVA: 0x00156055 File Offset: 0x00154255
		public string HashCode
		{
			get
			{
				return this._result.VirtualPathDependenciesHash;
			}
		}

		// Token: 0x17001BC2 RID: 7106
		// (get) Token: 0x060061D3 RID: 25043 RVA: 0x00156062 File Offset: 0x00154262
		public IEnumerable VirtualPaths
		{
			get
			{
				return this._result.VirtualPathDependencies;
			}
		}

		// Token: 0x040032D6 RID: 13014
		private BuildResult _result;
	}
}
