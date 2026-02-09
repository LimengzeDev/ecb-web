using System;
using System.ComponentModel;

namespace System.Net
{
	// Token: 0x02000178 RID: 376
	public class UploadValuesCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000DF0 RID: 3568 RVA: 0x000496D3 File Offset: 0x000478D3
		internal UploadValuesCompletedEventArgs(byte[] result, Exception exception, bool cancelled, object userToken) : base(exception, cancelled, userToken)
		{
			this.m_Result = result;
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000DF1 RID: 3569 RVA: 0x000496E6 File Offset: 0x000478E6
		public byte[] Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return this.m_Result;
			}
		}

		// Token: 0x04001207 RID: 4615
		private byte[] m_Result;
	}
}
