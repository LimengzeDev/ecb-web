using System;

namespace System.Web.Compilation
{
	// Token: 0x02000819 RID: 2073
	internal class BuildResultCompiledGlobalAsaxType : BuildResultCompiledType
	{
		// Token: 0x06006357 RID: 25431 RVA: 0x0015BE13 File Offset: 0x0015A013
		public BuildResultCompiledGlobalAsaxType()
		{
		}

		// Token: 0x06006358 RID: 25432 RVA: 0x0015BE1B File Offset: 0x0015A01B
		public BuildResultCompiledGlobalAsaxType(Type t) : base(t)
		{
		}

		// Token: 0x06006359 RID: 25433 RVA: 0x0015BE50 File Offset: 0x0015A050
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.BuildResultCompiledGlobalAsaxType;
		}

		// Token: 0x17001C1E RID: 7198
		// (get) Token: 0x0600635A RID: 25434 RVA: 0x0015BE53 File Offset: 0x0015A053
		// (set) Token: 0x0600635B RID: 25435 RVA: 0x0015BE65 File Offset: 0x0015A065
		internal bool HasAppOrSessionObjects
		{
			get
			{
				return this._flags[524288];
			}
			set
			{
				this._flags[524288] = value;
			}
		}
	}
}
