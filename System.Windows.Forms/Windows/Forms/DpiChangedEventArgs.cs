using System;
using System.ComponentModel;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x02000223 RID: 547
	public sealed class DpiChangedEventArgs : CancelEventArgs
	{
		// Token: 0x06002146 RID: 8518 RVA: 0x000A47F0 File Offset: 0x000A29F0
		internal DpiChangedEventArgs(int old, Message m)
		{
			this.DeviceDpiOld = old;
			this.DeviceDpiNew = NativeMethods.Util.SignedLOWORD(m.WParam);
			NativeMethods.RECT rect = (NativeMethods.RECT)UnsafeNativeMethods.PtrToStructure(m.LParam, typeof(NativeMethods.RECT));
			this.SuggestedRectangle = Rectangle.FromLTRB(rect.left, rect.top, rect.right, rect.bottom);
		}

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06002147 RID: 8519 RVA: 0x000A485B File Offset: 0x000A2A5B
		// (set) Token: 0x06002148 RID: 8520 RVA: 0x000A4863 File Offset: 0x000A2A63
		public int DeviceDpiOld { get; private set; }

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06002149 RID: 8521 RVA: 0x000A486C File Offset: 0x000A2A6C
		// (set) Token: 0x0600214A RID: 8522 RVA: 0x000A4874 File Offset: 0x000A2A74
		public int DeviceDpiNew { get; private set; }

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x0600214B RID: 8523 RVA: 0x000A487D File Offset: 0x000A2A7D
		// (set) Token: 0x0600214C RID: 8524 RVA: 0x000A4885 File Offset: 0x000A2A85
		public Rectangle SuggestedRectangle { get; private set; }

		// Token: 0x0600214D RID: 8525 RVA: 0x000A488E File Offset: 0x000A2A8E
		public override string ToString()
		{
			return string.Format("was: {0}, now: {1}", this.DeviceDpiOld, this.DeviceDpiNew);
		}
	}
}
