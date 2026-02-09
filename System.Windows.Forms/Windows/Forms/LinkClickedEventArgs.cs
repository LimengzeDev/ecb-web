using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x020002B2 RID: 690
	[ComVisible(true)]
	public class LinkClickedEventArgs : EventArgs
	{
		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x060027EA RID: 10218 RVA: 0x000BA1B1 File Offset: 0x000B83B1
		public string LinkText
		{
			get
			{
				return this.linkText;
			}
		}

		// Token: 0x060027EB RID: 10219 RVA: 0x000BA1B9 File Offset: 0x000B83B9
		public LinkClickedEventArgs(string linkText)
		{
			this.linkText = linkText;
		}

		// Token: 0x0400117C RID: 4476
		private string linkText;
	}
}
