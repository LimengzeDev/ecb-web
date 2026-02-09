using System;
using System.Security;
using System.Threading;
using Microsoft.Win32;

namespace System.Diagnostics
{
	// Token: 0x02000490 RID: 1168
	internal class MessageBoxPopup
	{
		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x06002B45 RID: 11077 RVA: 0x000C48C9 File Offset: 0x000C2AC9
		// (set) Token: 0x06002B46 RID: 11078 RVA: 0x000C48D1 File Offset: 0x000C2AD1
		public int ReturnValue { get; set; }

		// Token: 0x06002B47 RID: 11079 RVA: 0x000C48DA File Offset: 0x000C2ADA
		[SecurityCritical]
		public MessageBoxPopup(string body, string title, int flags)
		{
			this.m_Event = new AutoResetEvent(false);
			this.m_Body = body;
			this.m_Title = title;
			this.m_Flags = flags;
		}

		// Token: 0x06002B48 RID: 11080 RVA: 0x000C4904 File Offset: 0x000C2B04
		public int ShowMessageBox()
		{
			Thread thread = new Thread(new ThreadStart(this.DoPopup));
			thread.Start();
			this.m_Event.WaitOne();
			return this.ReturnValue;
		}

		// Token: 0x06002B49 RID: 11081 RVA: 0x000C493B File Offset: 0x000C2B3B
		[SecuritySafeCritical]
		public void DoPopup()
		{
			this.ReturnValue = SafeNativeMethods.MessageBox(IntPtr.Zero, this.m_Body, this.m_Title, this.m_Flags);
			this.m_Event.Set();
		}

		// Token: 0x04002662 RID: 9826
		private AutoResetEvent m_Event;

		// Token: 0x04002663 RID: 9827
		private string m_Body;

		// Token: 0x04002664 RID: 9828
		private string m_Title;

		// Token: 0x04002665 RID: 9829
		private int m_Flags;
	}
}
