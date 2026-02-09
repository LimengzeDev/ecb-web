using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x02000328 RID: 808
	[ComVisible(true)]
	public class QueryContinueDragEventArgs : EventArgs
	{
		// Token: 0x06003217 RID: 12823 RVA: 0x000EA20F File Offset: 0x000E840F
		public QueryContinueDragEventArgs(int keyState, bool escapePressed, DragAction action)
		{
			this.keyState = keyState;
			this.escapePressed = escapePressed;
			this.action = action;
		}

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x06003218 RID: 12824 RVA: 0x000EA22C File Offset: 0x000E842C
		public int KeyState
		{
			get
			{
				return this.keyState;
			}
		}

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x06003219 RID: 12825 RVA: 0x000EA234 File Offset: 0x000E8434
		public bool EscapePressed
		{
			get
			{
				return this.escapePressed;
			}
		}

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x0600321A RID: 12826 RVA: 0x000EA23C File Offset: 0x000E843C
		// (set) Token: 0x0600321B RID: 12827 RVA: 0x000EA244 File Offset: 0x000E8444
		public DragAction Action
		{
			get
			{
				return this.action;
			}
			set
			{
				this.action = value;
			}
		}

		// Token: 0x04001E36 RID: 7734
		private readonly int keyState;

		// Token: 0x04001E37 RID: 7735
		private readonly bool escapePressed;

		// Token: 0x04001E38 RID: 7736
		private DragAction action;
	}
}
