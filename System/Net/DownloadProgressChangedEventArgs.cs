using System;
using System.ComponentModel;

namespace System.Net
{
	// Token: 0x0200017A RID: 378
	public class DownloadProgressChangedEventArgs : ProgressChangedEventArgs
	{
		// Token: 0x06000DF6 RID: 3574 RVA: 0x000496F4 File Offset: 0x000478F4
		internal DownloadProgressChangedEventArgs(int progressPercentage, object userToken, long bytesReceived, long totalBytesToReceive) : base(progressPercentage, userToken)
		{
			this.m_BytesReceived = bytesReceived;
			this.m_TotalBytesToReceive = totalBytesToReceive;
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x0004970D File Offset: 0x0004790D
		public long BytesReceived
		{
			get
			{
				return this.m_BytesReceived;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x00049715 File Offset: 0x00047915
		public long TotalBytesToReceive
		{
			get
			{
				return this.m_TotalBytesToReceive;
			}
		}

		// Token: 0x04001208 RID: 4616
		private long m_BytesReceived;

		// Token: 0x04001209 RID: 4617
		private long m_TotalBytesToReceive;
	}
}
