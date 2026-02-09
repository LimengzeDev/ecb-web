using System;
using System.Collections;

namespace System.Windows.Forms.Design.Behavior
{
	// Token: 0x02000373 RID: 883
	public class BehaviorDragDropEventArgs : EventArgs
	{
		// Token: 0x0600242E RID: 9262 RVA: 0x000E0A50 File Offset: 0x000DEC50
		public BehaviorDragDropEventArgs(ICollection dragComponents)
		{
			this.dragComponents = dragComponents;
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x0600242F RID: 9263 RVA: 0x000E0A5F File Offset: 0x000DEC5F
		public ICollection DragComponents
		{
			get
			{
				return this.dragComponents;
			}
		}

		// Token: 0x04001A4E RID: 6734
		private ICollection dragComponents;
	}
}
