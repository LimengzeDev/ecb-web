using System;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32;

namespace System.Diagnostics
{
	// Token: 0x020004F4 RID: 1268
	internal class ShellExecuteHelper
	{
		// Token: 0x0600301B RID: 12315 RVA: 0x000D9186 File Offset: 0x000D7386
		public ShellExecuteHelper(NativeMethods.ShellExecuteInfo executeInfo)
		{
			this._executeInfo = executeInfo;
		}

		// Token: 0x0600301C RID: 12316 RVA: 0x000D9198 File Offset: 0x000D7398
		public void ShellExecuteFunction()
		{
			if (!(this._succeeded = NativeMethods.ShellExecuteEx(this._executeInfo)))
			{
				this._errorCode = Marshal.GetLastWin32Error();
			}
		}

		// Token: 0x0600301D RID: 12317 RVA: 0x000D91C8 File Offset: 0x000D73C8
		public bool ShellExecuteOnSTAThread()
		{
			if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
			{
				ThreadStart start = new ThreadStart(this.ShellExecuteFunction);
				Thread thread = new Thread(start);
				thread.SetApartmentState(ApartmentState.STA);
				thread.Start();
				thread.Join();
			}
			else
			{
				this.ShellExecuteFunction();
			}
			return this._succeeded;
		}

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x0600301E RID: 12318 RVA: 0x000D9216 File Offset: 0x000D7416
		public int ErrorCode
		{
			get
			{
				return this._errorCode;
			}
		}

		// Token: 0x04002866 RID: 10342
		private NativeMethods.ShellExecuteInfo _executeInfo;

		// Token: 0x04002867 RID: 10343
		private int _errorCode;

		// Token: 0x04002868 RID: 10344
		private bool _succeeded;
	}
}
