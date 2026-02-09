using System;
using System.Collections;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x02000249 RID: 585
	internal class MasterPageDependencyParser : UserControlDependencyParser
	{
		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06001B0A RID: 6922 RVA: 0x00054E4A File Offset: 0x0005304A
		internal override string DefaultDirectiveName
		{
			get
			{
				return "master";
			}
		}

		// Token: 0x06001B0B RID: 6923 RVA: 0x00054E54 File Offset: 0x00053054
		internal override void ProcessDirective(string directiveName, IDictionary directive)
		{
			base.ProcessDirective(directiveName, directive);
			if (StringUtil.EqualsIgnoreCase(directiveName, "masterType"))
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
