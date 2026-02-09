using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000346 RID: 838
	[ConstructorNeedsTag(true)]
	public class HtmlGenericControl : HtmlContainerControl
	{
		// Token: 0x060026A1 RID: 9889 RVA: 0x0007E878 File Offset: 0x0007CA78
		public HtmlGenericControl() : this("span")
		{
		}

		// Token: 0x060026A2 RID: 9890 RVA: 0x0007E885 File Offset: 0x0007CA85
		public HtmlGenericControl(string tag)
		{
			if (tag == null)
			{
				tag = string.Empty;
			}
			this._tagName = tag;
		}

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x060026A3 RID: 9891 RVA: 0x0007E6FC File Offset: 0x0007C8FC
		// (set) Token: 0x060026A4 RID: 9892 RVA: 0x0007E89E File Offset: 0x0007CA9E
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new string TagName
		{
			get
			{
				return this._tagName;
			}
			set
			{
				this._tagName = value;
			}
		}
	}
}
