using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x020002B6 RID: 694
	[ComVisible(true)]
	public class LinkLabelLinkClickedEventArgs : EventArgs
	{
		// Token: 0x0600285A RID: 10330 RVA: 0x000BC71C File Offset: 0x000BA91C
		public LinkLabelLinkClickedEventArgs(LinkLabel.Link link)
		{
			this.link = link;
			this.button = MouseButtons.Left;
		}

		// Token: 0x0600285B RID: 10331 RVA: 0x000BC736 File Offset: 0x000BA936
		public LinkLabelLinkClickedEventArgs(LinkLabel.Link link, MouseButtons button) : this(link)
		{
			this.button = button;
		}

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x0600285C RID: 10332 RVA: 0x000BC746 File Offset: 0x000BA946
		public MouseButtons Button
		{
			get
			{
				return this.button;
			}
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x0600285D RID: 10333 RVA: 0x000BC74E File Offset: 0x000BA94E
		public LinkLabel.Link Link
		{
			get
			{
				return this.link;
			}
		}

		// Token: 0x04001190 RID: 4496
		private readonly LinkLabel.Link link;

		// Token: 0x04001191 RID: 4497
		private readonly MouseButtons button;
	}
}
