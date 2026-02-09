using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x02000863 RID: 2147
	internal abstract class TemplateControlBuildProvider : BaseTemplateBuildProvider
	{
		// Token: 0x06006573 RID: 25971 RVA: 0x00002AA3 File Offset: 0x00000CA3
		internal virtual DependencyParser CreateDependencyParser()
		{
			return null;
		}

		// Token: 0x06006574 RID: 25972 RVA: 0x00164BFC File Offset: 0x00162DFC
		internal override ICollection GetBuildResultVirtualPathDependencies()
		{
			DependencyParser dependencyParser = this.CreateDependencyParser();
			if (dependencyParser == null)
			{
				return null;
			}
			dependencyParser.Init(base.VirtualPathObject);
			return dependencyParser.GetVirtualPathDependencies();
		}

		// Token: 0x06006575 RID: 25973 RVA: 0x00164C27 File Offset: 0x00162E27
		internal override BuildResult CreateBuildResult(CompilerResults results)
		{
			if (base.Parser.RequiresCompilation)
			{
				return base.CreateBuildResult(results);
			}
			return this.CreateNoCompileBuildResult();
		}

		// Token: 0x06006576 RID: 25974 RVA: 0x00164C44 File Offset: 0x00162E44
		public override Type GetGeneratedType(CompilerResults results)
		{
			return base.GetGeneratedType(results, true);
		}

		// Token: 0x06006577 RID: 25975
		internal abstract BuildResultNoCompileTemplateControl CreateNoCompileBuildResult();
	}
}
