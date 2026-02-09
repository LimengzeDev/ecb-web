using System;
using System.Drawing;

namespace System.Windows.Forms.Design.Behavior
{
	// Token: 0x02000394 RID: 916
	internal sealed class ToolboxSnapDragDropEventArgs : DragEventArgs
	{
		// Token: 0x0600255E RID: 9566 RVA: 0x000EA218 File Offset: 0x000E8418
		public ToolboxSnapDragDropEventArgs(ToolboxSnapDragDropEventArgs.SnapDirection snapDirections, Point offset, DragEventArgs origArgs) : base(origArgs.Data, origArgs.KeyState, origArgs.X, origArgs.Y, origArgs.AllowedEffect, origArgs.Effect)
		{
			this.snapDirections = snapDirections;
			this.offset = offset;
		}

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x0600255F RID: 9567 RVA: 0x000EA252 File Offset: 0x000E8452
		public ToolboxSnapDragDropEventArgs.SnapDirection SnapDirections
		{
			get
			{
				return this.snapDirections;
			}
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06002560 RID: 9568 RVA: 0x000EA25A File Offset: 0x000E845A
		public Point Offset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x04001B41 RID: 6977
		private ToolboxSnapDragDropEventArgs.SnapDirection snapDirections;

		// Token: 0x04001B42 RID: 6978
		private Point offset;

		// Token: 0x020005AE RID: 1454
		[Flags]
		public enum SnapDirection
		{
			// Token: 0x040022B1 RID: 8881
			None = 0,
			// Token: 0x040022B2 RID: 8882
			Top = 1,
			// Token: 0x040022B3 RID: 8883
			Bottom = 2,
			// Token: 0x040022B4 RID: 8884
			Right = 4,
			// Token: 0x040022B5 RID: 8885
			Left = 8
		}
	}
}
