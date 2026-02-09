using System;

namespace System.Windows.Forms
{
	// Token: 0x02000268 RID: 616
	public class HScrollProperties : ScrollProperties
	{
		// Token: 0x060024E7 RID: 9447 RVA: 0x000B2C99 File Offset: 0x000B0E99
		public HScrollProperties(ScrollableControl container) : base(container)
		{
		}

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x060024E8 RID: 9448 RVA: 0x000B2CA4 File Offset: 0x000B0EA4
		internal override int PageSize
		{
			get
			{
				return base.ParentControl.ClientRectangle.Width;
			}
		}

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x060024E9 RID: 9449 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		internal override int Orientation
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x060024EA RID: 9450 RVA: 0x000B2CC4 File Offset: 0x000B0EC4
		internal override int HorizontalDisplayPosition
		{
			get
			{
				return -this.value;
			}
		}

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x060024EB RID: 9451 RVA: 0x000B2CD0 File Offset: 0x000B0ED0
		internal override int VerticalDisplayPosition
		{
			get
			{
				return base.ParentControl.DisplayRectangle.Y;
			}
		}
	}
}
