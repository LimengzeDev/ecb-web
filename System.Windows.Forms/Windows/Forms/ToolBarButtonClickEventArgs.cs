using System;

namespace System.Windows.Forms
{
	// Token: 0x0200039B RID: 923
	public class ToolBarButtonClickEventArgs : EventArgs
	{
		// Token: 0x06003ABC RID: 15036 RVA: 0x00104E6B File Offset: 0x0010306B
		public ToolBarButtonClickEventArgs(ToolBarButton button)
		{
			this.button = button;
		}

		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x06003ABD RID: 15037 RVA: 0x00104E7A File Offset: 0x0010307A
		// (set) Token: 0x06003ABE RID: 15038 RVA: 0x00104E82 File Offset: 0x00103082
		public ToolBarButton Button
		{
			get
			{
				return this.button;
			}
			set
			{
				this.button = value;
			}
		}

		// Token: 0x04002325 RID: 8997
		private ToolBarButton button;
	}
}
