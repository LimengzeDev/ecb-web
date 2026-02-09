using System;
using System.Reflection;

namespace System.Web.Compilation
{
	// Token: 0x02000814 RID: 2068
	internal class BuildResultCompiledAssembly : BuildResultCompiledAssemblyBase
	{
		// Token: 0x0600632A RID: 25386 RVA: 0x0015B9D0 File Offset: 0x00159BD0
		internal BuildResultCompiledAssembly()
		{
		}

		// Token: 0x0600632B RID: 25387 RVA: 0x0015B9D8 File Offset: 0x00159BD8
		internal BuildResultCompiledAssembly(Assembly a)
		{
			this._assembly = a;
		}

		// Token: 0x0600632C RID: 25388 RVA: 0x000098C3 File Offset: 0x00007AC3
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.BuildResultCompiledAssembly;
		}

		// Token: 0x17001C14 RID: 7188
		// (get) Token: 0x0600632D RID: 25389 RVA: 0x0015B9E7 File Offset: 0x00159BE7
		// (set) Token: 0x0600632E RID: 25390 RVA: 0x0015B9EF File Offset: 0x00159BEF
		internal override Assembly ResultAssembly
		{
			get
			{
				return this._assembly;
			}
			set
			{
				this._assembly = value;
			}
		}

		// Token: 0x0600632F RID: 25391 RVA: 0x0015B9F8 File Offset: 0x00159BF8
		internal override void GetPreservedAttributes(PreservationFileReader pfr)
		{
			base.GetPreservedAttributes(pfr);
			this.ResultAssembly = BuildResultCompiledAssemblyBase.GetPreservedAssembly(pfr);
		}

		// Token: 0x0400336F RID: 13167
		private Assembly _assembly;
	}
}
