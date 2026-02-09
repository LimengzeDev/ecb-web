using System;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x0200084F RID: 2127
	[BuildProviderAppliesTo(BuildProviderAppliesTo.Web)]
	internal class PageBuildProvider : TemplateControlBuildProvider
	{
		// Token: 0x060064F2 RID: 25842 RVA: 0x00161A02 File Offset: 0x0015FC02
		internal override DependencyParser CreateDependencyParser()
		{
			return new PageDependencyParser();
		}

		// Token: 0x060064F3 RID: 25843 RVA: 0x00161A09 File Offset: 0x0015FC09
		protected override TemplateParser CreateParser()
		{
			return new PageParser();
		}

		// Token: 0x060064F4 RID: 25844 RVA: 0x00161A10 File Offset: 0x0015FC10
		internal override BaseCodeDomTreeGenerator CreateCodeDomTreeGenerator(TemplateParser parser)
		{
			return new PageCodeDomTreeGenerator((PageParser)parser);
		}

		// Token: 0x060064F5 RID: 25845 RVA: 0x00161A1D File Offset: 0x0015FC1D
		internal override BuildResultNoCompileTemplateControl CreateNoCompileBuildResult()
		{
			return new BuildResultNoCompilePage(base.Parser.BaseType, base.Parser);
		}
	}
}
