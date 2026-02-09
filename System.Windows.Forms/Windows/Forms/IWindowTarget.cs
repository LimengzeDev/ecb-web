using System;

namespace System.Windows.Forms
{
	// Token: 0x020002A0 RID: 672
	public interface IWindowTarget
	{
		// Token: 0x0600270C RID: 9996
		void OnHandleChange(IntPtr newHandle);

		// Token: 0x0600270D RID: 9997
		void OnMessage(ref Message m);
	}
}
