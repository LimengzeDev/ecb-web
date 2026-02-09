using System;

namespace System.Windows.Forms
{
	// Token: 0x02000384 RID: 900
	public class ColumnStyle : TableLayoutStyle
	{
		// Token: 0x060038B5 RID: 14517 RVA: 0x000FE64C File Offset: 0x000FC84C
		public ColumnStyle()
		{
		}

		// Token: 0x060038B6 RID: 14518 RVA: 0x000FE654 File Offset: 0x000FC854
		public ColumnStyle(SizeType sizeType)
		{
			base.SizeType = sizeType;
		}

		// Token: 0x060038B7 RID: 14519 RVA: 0x000FE663 File Offset: 0x000FC863
		public ColumnStyle(SizeType sizeType, float width)
		{
			base.SizeType = sizeType;
			this.Width = width;
		}

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x060038B8 RID: 14520 RVA: 0x000FE679 File Offset: 0x000FC879
		// (set) Token: 0x060038B9 RID: 14521 RVA: 0x000FE681 File Offset: 0x000FC881
		public float Width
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
