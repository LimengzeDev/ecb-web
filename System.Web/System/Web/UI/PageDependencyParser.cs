using System;
using System.Collections;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x02000247 RID: 583
	internal class PageDependencyParser : TemplateControlDependencyParser
	{
		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06001B04 RID: 6916 RVA: 0x00054DA9 File Offset: 0x00052FA9
		internal override string DefaultDirectiveName
		{
			get
			{
				return "page";
			}
		}

		// Token: 0x06001B05 RID: 6917 RVA: 0x00054DB0 File Offset: 0x00052FB0
		protected override void PrepareParse()
		{
			if (base.PagesConfig != null && base.PagesConfig.MasterPageFileInternal != null && base.PagesConfig.MasterPageFileInternal.Length != 0)
			{
				base.AddDependency(VirtualPath.Create(base.PagesConfig.MasterPageFileInternal));
			}
		}

		// Token: 0x06001B06 RID: 6918 RVA: 0x00054DF0 File Offset: 0x00052FF0
		internal override void ProcessDirective(string directiveName, IDictionary directive)
		{
			base.ProcessDirective(directiveName, directive);
			if (StringUtil.EqualsIgnoreCase(directiveName, "previousPageType") || StringUtil.EqualsIgnoreCase(directiveName, "masterType"))
			{
				VirtualPath andRemoveVirtualPathAttribute = Util.GetAndRemoveVirtualPathAttribute(directive, "virtualPath");
				if (andRemoveVirtualPathAttribute != null)
				{
					base.AddDependency(andRemoveVirtualPathAttribute);
				}
			}
		}
	}
}
