using System;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000818 RID: 2072
	internal class BuildResultCompiledTemplateType : BuildResultCompiledType
	{
		// Token: 0x06006353 RID: 25427 RVA: 0x0015BE13 File Offset: 0x0015A013
		public BuildResultCompiledTemplateType()
		{
		}

		// Token: 0x06006354 RID: 25428 RVA: 0x0015BE1B File Offset: 0x0015A01B
		public BuildResultCompiledTemplateType(Type t) : base(t)
		{
		}

		// Token: 0x06006355 RID: 25429 RVA: 0x0012E25F File Offset: 0x0012C45F
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.BuildResultCompiledTemplateType;
		}

		// Token: 0x06006356 RID: 25430 RVA: 0x0015BE24 File Offset: 0x0015A024
		protected override void ComputeHashCode(HashCodeCombiner hashCodeCombiner)
		{
			base.ComputeHashCode(hashCodeCombiner);
			PagesSection pagesConfig = MTConfigUtil.GetPagesConfig(base.VirtualPath);
			hashCodeCombiner.AddObject(Util.GetRecompilationHash(pagesConfig));
		}
	}
}
