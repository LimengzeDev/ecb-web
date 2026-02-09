using System;
using System.ComponentModel;

namespace System.Net
{
	// Token: 0x02000170 RID: 368
	public class DownloadDataCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000DD8 RID: 3544 RVA: 0x0004964F File Offset: 0x0004784F
		internal DownloadDataCompletedEventArgs(byte[] result, Exception exception, bool cancelled, object userToken) : base(exception, cancelled, userToken)
		{
			this.m_Result = result;
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x00049662 File Offset: 0x00047862
		public byte[] Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return this.m_Result;
			}
		}

		// Token: 0x04001203 RID: 4611
		private byte[] m_Result;
	}
}
