using System;

namespace Microsoft.Web.UI.WebControls.Design
{
	// Token: 0x02000048 RID: 72
	public class ObjectImageUrlEditor : ObjectUrlEditor
	{
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x00013EF8 File Offset: 0x00012EF8
		protected override string Caption
		{
			get
			{
				return DesignUtil.GetStringResource("ImageUrlCaption");
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x00013F10 File Offset: 0x00012F10
		protected override string Filter
		{
			get
			{
				return DesignUtil.GetStringResource("ImageUrlFilter");
			}
		}
	}
}
