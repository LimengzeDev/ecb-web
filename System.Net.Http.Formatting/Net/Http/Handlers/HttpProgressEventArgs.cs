using System;
using System.ComponentModel;

namespace System.Net.Http.Handlers
{
	// Token: 0x0200001A RID: 26
	public class HttpProgressEventArgs : ProgressChangedEventArgs
	{
		// Token: 0x060000A4 RID: 164 RVA: 0x00004818 File Offset: 0x00002A18
		public HttpProgressEventArgs(int progressPercentage, object userToken, int bytesTransferred, long? totalBytes) : base(progressPercentage, userToken)
		{
			this.BytesTransferred = bytesTransferred;
			this.TotalBytes = totalBytes;
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00004831 File Offset: 0x00002A31
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00004839 File Offset: 0x00002A39
		public int BytesTransferred { get; private set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00004842 File Offset: 0x00002A42
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x0000484A File Offset: 0x00002A4A
		public long? TotalBytes { get; private set; }
	}
}
