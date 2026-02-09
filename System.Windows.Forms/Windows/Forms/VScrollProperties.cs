using System;

namespace System.Windows.Forms
{
	// Token: 0x02000422 RID: 1058
	public class VScrollProperties : ScrollProperties
	{
		// Token: 0x0600496D RID: 18797 RVA: 0x000B2C99 File Offset: 0x000B0E99
		public VScrollProperties(ScrollableControl container) : base(container)
		{
		}

		// Token: 0x1700120C RID: 4620
		// (get) Token: 0x0600496E RID: 18798 RVA: 0x00132880 File Offset: 0x00130A80
		internal override int PageSize
		{
			get
			{
				return base.ParentControl.ClientRectangle.Height;
			}
		}

		// Token: 0x1700120D RID: 4621
		// (get) Token: 0x0600496F RID: 18799 RVA: 0x0000E244 File Offset: 0x0000C444
		internal override int Orientation
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x1700120E RID: 4622
		// (get) Token: 0x06004970 RID: 18800 RVA: 0x001328A0 File Offset: 0x00130AA0
		internal override int HorizontalDisplayPosition
		{
			get
			{
				return base.ParentControl.DisplayRectangle.X;
			}
		}

		// Token: 0x1700120F RID: 4623
		// (get) Token: 0x06004971 RID: 18801 RVA: 0x000B2CC4 File Offset: 0x000B0EC4
		internal override int VerticalDisplayPosition
		{
			get
			{
				return -this.value;
			}
		}
	}
}
