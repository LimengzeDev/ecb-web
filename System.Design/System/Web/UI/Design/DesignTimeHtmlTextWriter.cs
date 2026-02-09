using System;
using System.IO;
using System.Security;
using System.Security.Permissions;

namespace System.Web.UI.Design
{
	// Token: 0x02000039 RID: 57
	[SecurityCritical]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	internal class DesignTimeHtmlTextWriter : HtmlTextWriter
	{
		// Token: 0x06000205 RID: 517 RVA: 0x0000DB84 File Offset: 0x0000BD84
		public DesignTimeHtmlTextWriter(TextWriter writer) : base(writer)
		{
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000DB8D File Offset: 0x0000BD8D
		public DesignTimeHtmlTextWriter(TextWriter writer, string tabString) : base(writer, tabString)
		{
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000DB97 File Offset: 0x0000BD97
		public override void AddAttribute(HtmlTextWriterAttribute key, string value)
		{
			if (key == HtmlTextWriterAttribute.Src || key == HtmlTextWriterAttribute.Href || key == HtmlTextWriterAttribute.Background)
			{
				base.AddAttribute(key.ToString(), value, key);
				return;
			}
			base.AddAttribute(key, value);
		}
	}
}
