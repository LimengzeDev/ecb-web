using System;
using System.ComponentModel;

namespace System.Drawing.Printing
{
	// Token: 0x02000067 RID: 103
	public class PrintEventArgs : CancelEventArgs
	{
		// Token: 0x060007F1 RID: 2033 RVA: 0x000207EC File Offset: 0x0001E9EC
		public PrintEventArgs()
		{
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x000207F4 File Offset: 0x0001E9F4
		internal PrintEventArgs(PrintAction action)
		{
			this.printAction = action;
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x060007F3 RID: 2035 RVA: 0x00020803 File Offset: 0x0001EA03
		public PrintAction PrintAction
		{
			get
			{
				return this.printAction;
			}
		}

		// Token: 0x040006EA RID: 1770
		private PrintAction printAction;
	}
}
