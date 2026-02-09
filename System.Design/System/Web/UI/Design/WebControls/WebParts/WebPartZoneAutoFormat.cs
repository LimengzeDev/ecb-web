using System;
using System.Design;
using System.Web.UI.WebControls.WebParts;

namespace System.Web.UI.Design.WebControls.WebParts
{
	// Token: 0x02000153 RID: 339
	internal sealed class WebPartZoneAutoFormat : ReflectionBasedAutoFormat
	{
		// Token: 0x06000BE1 RID: 3041 RVA: 0x0004B50B File Offset: 0x0004970B
		public WebPartZoneAutoFormat(string schemeName, string schemes) : base(schemeName, schemes)
		{
			base.Style.Width = 250;
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x0004B52C File Offset: 0x0004972C
		public override Control GetPreviewControl(Control runtimeControl)
		{
			WebPartZone webPartZone = (WebPartZone)base.GetPreviewControl(runtimeControl);
			if (webPartZone != null && webPartZone.WebParts.Count == 0)
			{
				webPartZone.ZoneTemplate = new WebPartZoneAutoFormat.AutoFormatTemplate();
			}
			return webPartZone;
		}

		// Token: 0x02000461 RID: 1121
		private sealed class AutoFormatTemplate : ITemplate
		{
			// Token: 0x06002992 RID: 10642 RVA: 0x000FAB2D File Offset: 0x000F8D2D
			public void InstantiateIn(Control container)
			{
				container.Controls.Add(new WebPartZoneAutoFormat.AutoFormatTemplate.SampleWebPart());
			}

			// Token: 0x020005CC RID: 1484
			private sealed class SampleWebPart : WebPart
			{
				// Token: 0x06003418 RID: 13336 RVA: 0x0011C3A8 File Offset: 0x0011A5A8
				public SampleWebPart()
				{
					this.Title = SR.GetString("WebPartZoneAutoFormat_SampleWebPartTitle");
					this.ID = "SampleWebPart";
				}

				// Token: 0x06003419 RID: 13337 RVA: 0x0011C3CB File Offset: 0x0011A5CB
				protected internal override void RenderContents(HtmlTextWriter writer)
				{
					writer.Write(SR.GetString("WebPartZoneAutoFormat_SampleWebPartContents"));
				}
			}
		}
	}
}
