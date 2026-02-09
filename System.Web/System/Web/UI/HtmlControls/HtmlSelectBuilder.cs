using System;
using System.Collections;
using System.Web.UI.WebControls;
using System.Web.Util;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000358 RID: 856
	public class HtmlSelectBuilder : ControlBuilder
	{
		// Token: 0x06002760 RID: 10080 RVA: 0x0007FF08 File Offset: 0x0007E108
		public override Type GetChildControlType(string tagName, IDictionary attribs)
		{
			if (StringUtil.EqualsIgnoreCase(tagName, "option"))
			{
				return typeof(ListItem);
			}
			return null;
		}

		// Token: 0x06002761 RID: 10081 RVA: 0x0000782E File Offset: 0x00005A2E
		public override bool AllowWhitespaceLiterals()
		{
			return false;
		}
	}
}
