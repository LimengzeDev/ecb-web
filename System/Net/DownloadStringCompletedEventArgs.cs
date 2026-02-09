using System;
using System.ComponentModel;

namespace System.Net
{
	// Token: 0x0200016E RID: 366
	public class DownloadStringCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000DD2 RID: 3538 RVA: 0x0004962E File Offset: 0x0004782E
		internal DownloadStringCompletedEventArgs(string result, Exception exception, bool cancelled, object userToken) : base(exception, cancelled, userToken)
		{
			this.m_Result = result;
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x00049641 File Offset: 0x00047841
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return this.m_Result;
			}
		}

		// Token: 0x04001202 RID: 4610
		private string m_Result;
	}
}
