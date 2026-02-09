using System;

namespace System.Windows.Forms
{
	// Token: 0x0200033F RID: 831
	internal sealed class RTLAwareMessageBox
	{
		// Token: 0x0600334F RID: 13135 RVA: 0x000EF097 File Offset: 0x000ED297
		public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options)
		{
			if (RTLAwareMessageBox.IsRTLResources)
			{
				options |= (MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
			}
			return MessageBox.Show(owner, text, caption, buttons, icon, defaultButton, options);
		}

		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x06003350 RID: 13136 RVA: 0x000EF0B9 File Offset: 0x000ED2B9
		public static bool IsRTLResources
		{
			get
			{
				return SR.GetString("RTL") != "RTL_False";
			}
		}
	}
}
