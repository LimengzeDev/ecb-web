using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004AE RID: 1198
	public sealed class RectangleHotSpot : HotSpot
	{
		// Token: 0x1700117A RID: 4474
		// (get) Token: 0x06003BE5 RID: 15333 RVA: 0x000C26DC File Offset: 0x000C08DC
		// (set) Token: 0x06003BE6 RID: 15334 RVA: 0x000C2705 File Offset: 0x000C0905
		[WebCategory("Appearance")]
		[DefaultValue(0)]
		[WebSysDescription("RectangleHotSpot_Bottom")]
		public int Bottom
		{
			get
			{
				object obj = base.ViewState["Bottom"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				base.ViewState["Bottom"] = value;
			}
		}

		// Token: 0x1700117B RID: 4475
		// (get) Token: 0x06003BE7 RID: 15335 RVA: 0x000C2720 File Offset: 0x000C0920
		// (set) Token: 0x06003BE8 RID: 15336 RVA: 0x000C2749 File Offset: 0x000C0949
		[WebCategory("Appearance")]
		[DefaultValue(0)]
		[WebSysDescription("RectangleHotSpot_Left")]
		public int Left
		{
			get
			{
				object obj = base.ViewState["Left"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				base.ViewState["Left"] = value;
			}
		}

		// Token: 0x1700117C RID: 4476
		// (get) Token: 0x06003BE9 RID: 15337 RVA: 0x000C2764 File Offset: 0x000C0964
		// (set) Token: 0x06003BEA RID: 15338 RVA: 0x000C278D File Offset: 0x000C098D
		[WebCategory("Appearance")]
		[DefaultValue(0)]
		[WebSysDescription("RectangleHotSpot_Right")]
		public int Right
		{
			get
			{
				object obj = base.ViewState["Right"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				base.ViewState["Right"] = value;
			}
		}

		// Token: 0x1700117D RID: 4477
		// (get) Token: 0x06003BEB RID: 15339 RVA: 0x000C27A8 File Offset: 0x000C09A8
		// (set) Token: 0x06003BEC RID: 15340 RVA: 0x000C27D1 File Offset: 0x000C09D1
		[WebCategory("Appearance")]
		[DefaultValue(0)]
		[WebSysDescription("RectangleHotSpot_Top")]
		public int Top
		{
			get
			{
				object obj = base.ViewState["Top"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				base.ViewState["Top"] = value;
			}
		}

		// Token: 0x1700117E RID: 4478
		// (get) Token: 0x06003BED RID: 15341 RVA: 0x000C27E9 File Offset: 0x000C09E9
		protected internal override string MarkupName
		{
			get
			{
				return "rect";
			}
		}

		// Token: 0x06003BEE RID: 15342 RVA: 0x000C27F0 File Offset: 0x000C09F0
		public override string GetCoordinates()
		{
			return string.Concat(new object[]
			{
				this.Left,
				",",
				this.Top,
				",",
				this.Right,
				",",
				this.Bottom
			});
		}
	}
}
