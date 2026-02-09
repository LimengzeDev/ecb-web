using System;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000327 RID: 807
	internal static class RTLAwareMessageBox
	{
		// Token: 0x06001FE4 RID: 8164 RVA: 0x000C1241 File Offset: 0x000BF441
		public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options)
		{
			if (RTLAwareMessageBox.IsRTLResources)
			{
				options |= (MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
			}
			return MessageBox.Show(owner, text, caption, buttons, icon, defaultButton, options);
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06001FE5 RID: 8165 RVA: 0x000C1263 File Offset: 0x000BF463
		public static bool IsRTLResources
		{
			get
			{
				return SR.GetString("RTL") != "RTL_False";
			}
		}
	}
}
