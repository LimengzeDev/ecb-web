using System;

namespace System.Windows.Forms
{
	// Token: 0x02000385 RID: 901
	public class RowStyle : TableLayoutStyle
	{
		// Token: 0x060038BA RID: 14522 RVA: 0x000FE64C File Offset: 0x000FC84C
		public RowStyle()
		{
		}

		// Token: 0x060038BB RID: 14523 RVA: 0x000FE654 File Offset: 0x000FC854
		public RowStyle(SizeType sizeType)
		{
			base.SizeType = sizeType;
		}

		// Token: 0x060038BC RID: 14524 RVA: 0x000FE68A File Offset: 0x000FC88A
		public RowStyle(SizeType sizeType, float height)
		{
			base.SizeType = sizeType;
			this.Height = height;
		}

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x060038BD RID: 14525 RVA: 0x000FE679 File Offset: 0x000FC879
		// (set) Token: 0x060038BE RID: 14526 RVA: 0x000FE681 File Offset: 0x000FC881
		public float Height
		{
			get
			{
				return base.Size;
			}
			set
			{
				base.Size = value;
			}
		}
	}
}
