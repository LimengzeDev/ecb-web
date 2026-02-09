using System;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x02000849 RID: 2121
	[BuildProviderAppliesTo(BuildProviderAppliesTo.Web | BuildProviderAppliesTo.Code)]
	internal class MasterPageBuildProvider : UserControlBuildProvider
	{
		// Token: 0x060064B9 RID: 25785 RVA: 0x00160A87 File Offset: 0x0015EC87
		internal override DependencyParser CreateDependencyParser()
		{
			return new MasterPageDependencyParser();
		}

		// Token: 0x060064BA RID: 25786 RVA: 0x00160A8E File Offset: 0x0015EC8E
		protected override TemplateParser CreateParser()
		{
			return new MasterPageParser();
		}

		// Token: 0x060064BB RID: 25787 RVA: 0x00160A95 File Offset: 0x0015EC95
		internal override BaseCodeDomTreeGenerator CreateCodeDomTreeGenerator(TemplateParser parser)
		{
			return new MasterPageCodeDomTreeGenerator((MasterPageParser)parser);
		}

		// Token: 0x060064BC RID: 25788 RVA: 0x00160AA2 File Offset: 0x0015ECA2
		internal override BuildResultNoCompileTemplateControl CreateNoCompileBuildResult()
		{
			return new BuildResultNoCompileMasterPage(base.Parser.BaseType, base.Parser);
		}
	}
}
