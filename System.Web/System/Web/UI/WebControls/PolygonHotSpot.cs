using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004A1 RID: 1185
	public sealed class PolygonHotSpot : HotSpot
	{
		// Token: 0x1700115D RID: 4445
		// (get) Token: 0x06003B76 RID: 15222 RVA: 0x000C119C File Offset: 0x000BF39C
		// (set) Token: 0x06003B77 RID: 15223 RVA: 0x000C11C9 File Offset: 0x000BF3C9
		[DefaultValue("")]
		[WebCategory("Appearance")]
		[WebSysDescription("PolygonHotSpot_Coordinates")]
		public string Coordinates
		{
			get
			{
				string text = base.ViewState["Coordinates"] as string;
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.ViewState["Coordinates"] = value;
			}
		}

		// Token: 0x1700115E RID: 4446
		// (get) Token: 0x06003B78 RID: 15224 RVA: 0x000C11DC File Offset: 0x000BF3DC
		protected internal override string MarkupName
		{
			get
			{
				return "poly";
			}
		}

		// Token: 0x06003B79 RID: 15225 RVA: 0x000C11E3 File Offset: 0x000BF3E3
		public override string GetCoordinates()
		{
			return this.Coordinates;
		}
	}
}
