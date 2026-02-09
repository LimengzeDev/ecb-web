using System;
using System.ComponentModel;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x0200030C RID: 780
	public class PopupEventArgs : CancelEventArgs
	{
		// Token: 0x06002F95 RID: 12181 RVA: 0x000DB42A File Offset: 0x000D962A
		public PopupEventArgs(IWin32Window associatedWindow, Control associatedControl, bool isBalloon, Size size)
		{
			this.associatedWindow = associatedWindow;
			this.size = size;
			this.associatedControl = associatedControl;
			this.isBalloon = isBalloon;
		}

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x06002F96 RID: 12182 RVA: 0x000DB44F File Offset: 0x000D964F
		public IWin32Window AssociatedWindow
		{
			get
			{
				return this.associatedWindow;
			}
		}

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x06002F97 RID: 12183 RVA: 0x000DB457 File Offset: 0x000D9657
		public Control AssociatedControl
		{
			get
			{
				return this.associatedControl;
			}
		}

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x06002F98 RID: 12184 RVA: 0x000DB45F File Offset: 0x000D965F
		public bool IsBalloon
		{
			get
			{
				return this.isBalloon;
			}
		}

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06002F99 RID: 12185 RVA: 0x000DB467 File Offset: 0x000D9667
		// (set) Token: 0x06002F9A RID: 12186 RVA: 0x000DB46F File Offset: 0x000D966F
		public Size ToolTipSize
		{
			get
			{
				return this.size;
			}
			set
			{
				this.size = value;
			}
		}

		// Token: 0x04001D86 RID: 7558
		private IWin32Window associatedWindow;

		// Token: 0x04001D87 RID: 7559
		private Size size;

		// Token: 0x04001D88 RID: 7560
		private Control associatedControl;

		// Token: 0x04001D89 RID: 7561
		private bool isBalloon;
	}
}
