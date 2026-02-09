using System;
using System.IO;
using System.Net.Http.Internal;

namespace System.Net.Http.Handlers
{
	// Token: 0x0200001F RID: 31
	internal class ProgressWriteAsyncResult : AsyncResult
	{
		// Token: 0x060000CD RID: 205 RVA: 0x0000509C File Offset: 0x0000329C
		public ProgressWriteAsyncResult(Stream innerStream, ProgressStream progressStream, byte[] buffer, int offset, int count, AsyncCallback callback, object state) : base(callback, state)
		{
			this._innerStream = innerStream;
			this._progressStream = progressStream;
			this._count = count;
			try
			{
				IAsyncResult asyncResult = innerStream.BeginWrite(buffer, offset, count, ProgressWriteAsyncResult._writeCompletedCallback, this);
				if (asyncResult.CompletedSynchronously)
				{
					this.WriteCompleted(asyncResult);
				}
			}
			catch (Exception exception)
			{
				base.Complete(true, exception);
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00005108 File Offset: 0x00003308
		private static void WriteCompletedCallback(IAsyncResult result)
		{
			if (result.CompletedSynchronously)
			{
				return;
			}
			ProgressWriteAsyncResult progressWriteAsyncResult = (ProgressWriteAsyncResult)result.AsyncState;
			try
			{
				progressWriteAsyncResult.WriteCompleted(result);
			}
			catch (Exception exception)
			{
				progressWriteAsyncResult.Complete(false, exception);
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00005150 File Offset: 0x00003350
		private void WriteCompleted(IAsyncResult result)
		{
			this._innerStream.EndWrite(result);
			this._progressStream.ReportBytesSent(this._count, base.AsyncState);
			base.Complete(result.CompletedSynchronously);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00005181 File Offset: 0x00003381
		public static void End(IAsyncResult result)
		{
			AsyncResult.End<ProgressWriteAsyncResult>(result);
		}

		// Token: 0x04000035 RID: 53
		private static readonly AsyncCallback _writeCompletedCallback = new AsyncCallback(ProgressWriteAsyncResult.WriteCompletedCallback);

		// Token: 0x04000036 RID: 54
		private readonly Stream _innerStream;

		// Token: 0x04000037 RID: 55
		private readonly ProgressStream _progressStream;

		// Token: 0x04000038 RID: 56
		private readonly int _count;
	}
}
