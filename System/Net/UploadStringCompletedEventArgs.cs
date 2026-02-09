using System;
using System.ComponentModel;

namespace System.Net
{
	// Token: 0x02000172 RID: 370
	public class UploadStringCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000DDE RID: 3550 RVA: 0x00049670 File Offset: 0x00047870
		internal UploadStringCompletedEventArgs(string result, Exception exception, bool cancelled, object userToken) : base(exception, cancelled, userToken)
		{
			this.m_Result = result;
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x00049683 File Offset: 0x00047883
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return this.m_Result;
			}
		}

		// Token: 0x04001204 RID: 4612
		private string m_Result;
	}
}
