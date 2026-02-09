using System;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x02000867 RID: 2151
	[BuildProviderAppliesTo(BuildProviderAppliesTo.Web | BuildProviderAppliesTo.Code)]
	internal class UserControlBuildProvider : TemplateControlBuildProvider
	{
		// Token: 0x06006591 RID: 26001 RVA: 0x001658CC File Offset: 0x00163ACC
		internal override DependencyParser CreateDependencyParser()
		{
			return new UserControlDependencyParser();
		}

		// Token: 0x06006592 RID: 26002 RVA: 0x001658D3 File Offset: 0x00163AD3
		protected override TemplateParser CreateParser()
		{
			return new UserControlParser();
		}

		// Token: 0x06006593 RID: 26003 RVA: 0x001658DA File Offset: 0x00163ADA
		internal override BaseCodeDomTreeGenerator CreateCodeDomTreeGenerator(TemplateParser parser)
		{
			return new UserControlCodeDomTreeGenerator((UserControlParser)parser);
		}

		// Token: 0x06006594 RID: 26004 RVA: 0x001658E7 File Offset: 0x00163AE7
		internal override BuildResultNoCompileTemplateControl CreateNoCompileBuildResult()
		{
			return new BuildResultNoCompileUserControl(base.Parser.BaseType, base.Parser);
		}
	}
}
