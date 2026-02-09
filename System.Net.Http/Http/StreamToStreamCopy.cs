using System;
using System.IO;
using System.Threading.Tasks;

namespace System.Net.Http
{
	// Token: 0x0200004C RID: 76
	internal class StreamToStreamCopy
	{
		// Token: 0x06000422 RID: 1058 RVA: 0x00010644 File Offset: 0x0000E844
		public StreamToStreamCopy(Stream source, Stream destination, int bufferSize, bool disposeSource)
		{
			this.buffer = new byte[bufferSize];
			this.source = source;
			this.destination = destination;
			this.sourceIsMemoryStream = (source is MemoryStream);
			this.destinationIsMemoryStream = (destination is MemoryStream);
			this.bufferSize = bufferSize;
			this.bufferReadCallback = new AsyncCallback(this.BufferReadCallback);
			this.bufferWrittenCallback = new AsyncCallback(this.BufferWrittenCallback);
			this.disposeSource = disposeSource;
			this.tcs = new TaskCompletionSource<object>();
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x000106D0 File Offset: 0x0000E8D0
		public Task StartAsync()
		{
			if (this.sourceIsMemoryStream && this.destinationIsMemoryStream)
			{
				MemoryStream memoryStream = this.source as MemoryStream;
				try
				{
					int num = (int)memoryStream.Position;
					this.destination.Write(memoryStream.ToArray(), num, (int)this.source.Length - num);
					this.SetCompleted(null);
					goto IL_5D;
				}
				catch (Exception completed)
				{
					this.SetCompleted(completed);
					goto IL_5D;
				}
			}
			this.StartRead();
			IL_5D:
			return this.tcs.Task;
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00010758 File Offset: 0x0000E958
		private void StartRead()
		{
			try
			{
				for (;;)
				{
					bool flag;
					if (this.sourceIsMemoryStream)
					{
						int num = this.source.Read(this.buffer, 0, this.bufferSize);
						if (num == 0)
						{
							break;
						}
						flag = this.TryStartWriteSync(num);
					}
					else
					{
						IAsyncResult asyncResult = this.source.BeginRead(this.buffer, 0, this.bufferSize, this.bufferReadCallback, null);
						flag = asyncResult.CompletedSynchronously;
						if (flag)
						{
							int num = this.source.EndRead(asyncResult);
							if (num == 0)
							{
								goto Block_4;
							}
							flag = this.TryStartWriteSync(num);
						}
					}
					if (!flag)
					{
						goto Block_5;
					}
				}
				this.SetCompleted(null);
				return;
				Block_4:
				this.SetCompleted(null);
				Block_5:;
			}
			catch (Exception completed)
			{
				this.SetCompleted(completed);
			}
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00010810 File Offset: 0x0000EA10
		private bool TryStartWriteSync(int bytesRead)
		{
			if (this.destinationIsMemoryStream)
			{
				this.destination.Write(this.buffer, 0, bytesRead);
				return true;
			}
			IAsyncResult asyncResult = this.destination.BeginWrite(this.buffer, 0, bytesRead, this.bufferWrittenCallback, null);
			if (asyncResult.CompletedSynchronously)
			{
				this.destination.EndWrite(asyncResult);
				return true;
			}
			return false;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0001086C File Offset: 0x0000EA6C
		private void BufferReadCallback(IAsyncResult ar)
		{
			if (!ar.CompletedSynchronously)
			{
				try
				{
					int num = this.source.EndRead(ar);
					if (num == 0)
					{
						this.SetCompleted(null);
					}
					else if (this.TryStartWriteSync(num))
					{
						this.StartRead();
					}
				}
				catch (Exception completed)
				{
					this.SetCompleted(completed);
				}
			}
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x000108C8 File Offset: 0x0000EAC8
		private void BufferWrittenCallback(IAsyncResult ar)
		{
			if (!ar.CompletedSynchronously)
			{
				try
				{
					this.destination.EndWrite(ar);
					this.StartRead();
				}
				catch (Exception completed)
				{
					this.SetCompleted(completed);
				}
			}
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0001090C File Offset: 0x0000EB0C
		private void SetCompleted(Exception error)
		{
			try
			{
				if (this.disposeSource)
				{
					this.source.Dispose();
				}
			}
			catch (Exception e)
			{
				if (Logging.On)
				{
					Logging.Exception(Logging.Http, this, "SetCompleted", e);
				}
			}
			if (error == null)
			{
				this.tcs.TrySetResult(null);
				return;
			}
			this.tcs.TrySetException(error);
		}

		// Token: 0x0400013E RID: 318
		private byte[] buffer;

		// Token: 0x0400013F RID: 319
		private int bufferSize;

		// Token: 0x04000140 RID: 320
		private Stream source;

		// Token: 0x04000141 RID: 321
		private Stream destination;

		// Token: 0x04000142 RID: 322
		private AsyncCallback bufferReadCallback;

		// Token: 0x04000143 RID: 323
		private AsyncCallback bufferWrittenCallback;

		// Token: 0x04000144 RID: 324
		private TaskCompletionSource<object> tcs;

		// Token: 0x04000145 RID: 325
		private bool sourceIsMemoryStream;

		// Token: 0x04000146 RID: 326
		private bool destinationIsMemoryStream;

		// Token: 0x04000147 RID: 327
		private bool disposeSource;
	}
}
