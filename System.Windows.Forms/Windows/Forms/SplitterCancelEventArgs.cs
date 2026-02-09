using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x0200035E RID: 862
	public class SplitterCancelEventArgs : CancelEventArgs
	{
		// Token: 0x0600362A RID: 13866 RVA: 0x000F7701 File Offset: 0x000F5901
		public SplitterCancelEventArgs(int mouseCursorX, int mouseCursorY, int splitX, int splitY) : base(false)
		{
			this.mouseCursorX = mouseCursorX;
			this.mouseCursorY = mouseCursorY;
			this.splitX = splitX;
			this.splitY = splitY;
		}

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x0600362B RID: 13867 RVA: 0x000F7727 File Offset: 0x000F5927
		public int MouseCursorX
		{
			get
			{
				return this.mouseCursorX;
			}
		}

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x0600362C RID: 13868 RVA: 0x000F772F File Offset: 0x000F592F
		public int MouseCursorY
		{
			get
			{
				return this.mouseCursorY;
			}
		}

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x0600362D RID: 13869 RVA: 0x000F7737 File Offset: 0x000F5937
		// (set) Token: 0x0600362E RID: 13870 RVA: 0x000F773F File Offset: 0x000F593F
		public int SplitX
		{
			get
			{
				return this.splitX;
			}
			set
			{
				this.splitX = value;
			}
		}

		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x0600362F RID: 13871 RVA: 0x000F7748 File Offset: 0x000F5948
		// (set) Token: 0x06003630 RID: 13872 RVA: 0x000F7750 File Offset: 0x000F5950
		public int SplitY
		{
			get
			{
				return this.splitY;
			}
			set
			{
				this.splitY = value;
			}
		}

		// Token: 0x040021AE RID: 8622
		private readonly int mouseCursorX;

		// Token: 0x040021AF RID: 8623
		private readonly int mouseCursorY;

		// Token: 0x040021B0 RID: 8624
		private int splitX;

		// Token: 0x040021B1 RID: 8625
		private int splitY;
	}
}
