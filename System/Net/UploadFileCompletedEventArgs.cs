using System;
using System.ComponentModel;

namespace System.Net
{
	// Token: 0x02000176 RID: 374
	public class UploadFileCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000DEA RID: 3562 RVA: 0x000496B2 File Offset: 0x000478B2
		internal UploadFileCompletedEventArgs(byte[] result, Exception exception, bool cancelled, object userToken) : base(exception, cancelled, userToken)
		{
			this.m_Result = result;
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000DEB RID: 3563 RVA: 0x000496C5 File Offset: 0x000478C5
		public byte[] Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return this.m_Result;
			}
		}

		// Token: 0x04001206 RID: 4614
		private byte[] m_Result;
	}
}
