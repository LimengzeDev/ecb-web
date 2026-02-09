using System;
using System.Collections;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000347 RID: 839
	public class HtmlHeadBuilder : ControlBuilder
	{
		// Token: 0x060026A5 RID: 9893 RVA: 0x0007E8A8 File Offset: 0x0007CAA8
		public override Type GetChildControlType(string tagName, IDictionary attribs)
		{
			if (string.Equals(tagName, "title", StringComparison.OrdinalIgnoreCase))
			{
				return typeof(HtmlTitle);
			}
			if (string.Equals(tagName, "link", StringComparison.OrdinalIgnoreCase))
			{
				return typeof(HtmlLink);
			}
			if (string.Equals(tagName, "meta", StringComparison.OrdinalIgnoreCase))
			{
				return typeof(HtmlMeta);
			}
			return null;
		}

		// Token: 0x060026A6 RID: 9894 RVA: 0x0000782E File Offset: 0x00005A2E
		public override bool AllowWhitespaceLiterals()
		{
			return false;
		}
	}
}
