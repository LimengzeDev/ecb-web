using System;
using System.ComponentModel;

namespace System.Net
{
	// Token: 0x02000174 RID: 372
	public class UploadDataCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000DE4 RID: 3556 RVA: 0x00049691 File Offset: 0x00047891
		internal UploadDataCompletedEventArgs(byte[] result, Exception exception, bool cancelled, object userToken) : base(exception, cancelled, userToken)
		{
			this.m_Result = result;
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x000496A4 File Offset: 0x000478A4
		public byte[] Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return this.m_Result;
			}
		}

		// Token: 0x04001205 RID: 4613
		private byte[] m_Result;
	}
}
