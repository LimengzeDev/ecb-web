using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Threading;

namespace System.Diagnostics
{
	// Token: 0x020004BD RID: 1213
	internal class AsyncStreamReader : IDisposable
	{
		// Token: 0x06002D4C RID: 11596 RVA: 0x000CBC20 File Offset: 0x000C9E20
		internal AsyncStreamReader(Process process, Stream stream, UserCallBack callback, Encoding encoding) : this(process, stream, callback, encoding, 1024)
		{
		}

		// Token: 0x06002D4D RID: 11597 RVA: 0x000CBC32 File Offset: 0x000C9E32
		internal AsyncStreamReader(Process process, Stream stream, UserCallBack callback, Encoding encoding, int bufferSize)
		{
			this.Init(process, stream, callback, encoding, bufferSize);
			this.messageQueue = new Queue();
		}

		// Token: 0x06002D4E RID: 11598 RVA: 0x000CBC54 File Offset: 0x000C9E54
		private void Init(Process process, Stream stream, UserCallBack callback, Encoding encoding, int bufferSize)
		{
			this.process = process;
			this.stream = stream;
			this.encoding = encoding;
			this.userCallBack = callback;
			this.decoder = encoding.GetDecoder();
			if (bufferSize < 128)
			{
				bufferSize = 128;
			}
			this.byteBuffer = new byte[bufferSize];
			this._maxCharsPerBuffer = encoding.GetMaxCharCount(bufferSize);
			this.charBuffer = new char[this._maxCharsPerBuffer];
			this.cancelOperation = false;
			this.eofEvent = new ManualResetEvent(false);
			this.sb = null;
			this.bLastCarriageReturn = false;
		}

		// Token: 0x06002D4F RID: 11599 RVA: 0x000CBCE9 File Offset: 0x000C9EE9
		public virtual void Close()
		{
			this.Dispose(true);
		}

		// Token: 0x06002D50 RID: 11600 RVA: 0x000CBCF2 File Offset: 0x000C9EF2
		void IDisposable.Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002D51 RID: 11601 RVA: 0x000CBD04 File Offset: 0x000C9F04
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.stream != null)
			{
				this.stream.Close();
			}
			if (this.stream != null)
			{
				this.stream = null;
				this.encoding = null;
				this.decoder = null;
				this.byteBuffer = null;
				this.charBuffer = null;
			}
			if (this.eofEvent != null)
			{
				this.eofEvent.Close();
				this.eofEvent = null;
			}
		}

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x06002D52 RID: 11602 RVA: 0x000CBD6C File Offset: 0x000C9F6C
		public virtual Encoding CurrentEncoding
		{
			get
			{
				return this.encoding;
			}
		}

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x06002D53 RID: 11603 RVA: 0x000CBD74 File Offset: 0x000C9F74
		public virtual Stream BaseStream
		{
			get
			{
				return this.stream;
			}
		}

		// Token: 0x06002D54 RID: 11604 RVA: 0x000CBD7C File Offset: 0x000C9F7C
		internal void BeginReadLine()
		{
			if (this.cancelOperation)
			{
				this.cancelOperation = false;
			}
			if (this.sb == null)
			{
				this.sb = new StringBuilder(1024);
				this.stream.BeginRead(this.byteBuffer, 0, this.byteBuffer.Length, new AsyncCallback(this.ReadBuffer), null);
				return;
			}
			this.FlushMessageQueue();
		}

		// Token: 0x06002D55 RID: 11605 RVA: 0x000CBDDF File Offset: 0x000C9FDF
		internal void CancelOperation()
		{
			this.cancelOperation = true;
		}

		// Token: 0x06002D56 RID: 11606 RVA: 0x000CBDE8 File Offset: 0x000C9FE8
		private void ReadBuffer(IAsyncResult ar)
		{
			int num;
			try
			{
				num = this.stream.EndRead(ar);
			}
			catch (IOException)
			{
				num = 0;
			}
			catch (OperationCanceledException)
			{
				num = 0;
			}
			if (num == 0)
			{
				Queue obj = this.messageQueue;
				lock (obj)
				{
					if (this.sb.Length != 0)
					{
						this.messageQueue.Enqueue(this.sb.ToString());
						this.sb.Length = 0;
					}
					this.messageQueue.Enqueue(null);
				}
				try
				{
					this.FlushMessageQueue();
					return;
				}
				finally
				{
					this.eofEvent.Set();
				}
			}
			int chars = this.decoder.GetChars(this.byteBuffer, 0, num, this.charBuffer, 0);
			this.sb.Append(this.charBuffer, 0, chars);
			this.GetLinesFromStringBuilder();
			this.stream.BeginRead(this.byteBuffer, 0, this.byteBuffer.Length, new AsyncCallback(this.ReadBuffer), null);
		}

		// Token: 0x06002D57 RID: 11607 RVA: 0x000CBF10 File Offset: 0x000CA110
		private void GetLinesFromStringBuilder()
		{
			int i = this.currentLinePos;
			int num = 0;
			int length = this.sb.Length;
			if (this.bLastCarriageReturn && length > 0 && this.sb[0] == '\n')
			{
				i = 1;
				num = 1;
				this.bLastCarriageReturn = false;
			}
			while (i < length)
			{
				char c = this.sb[i];
				if (c == '\r' || c == '\n')
				{
					string obj = this.sb.ToString(num, i - num);
					num = i + 1;
					if (c == '\r' && num < length && this.sb[num] == '\n')
					{
						num++;
						i++;
					}
					Queue obj2 = this.messageQueue;
					lock (obj2)
					{
						this.messageQueue.Enqueue(obj);
					}
				}
				i++;
			}
			if (length > 0 && this.sb[length - 1] == '\r')
			{
				this.bLastCarriageReturn = true;
			}
			if (num < length)
			{
				if (num == 0)
				{
					this.currentLinePos = i;
				}
				else
				{
					this.sb.Remove(0, num);
					this.currentLinePos = 0;
				}
			}
			else
			{
				this.sb.Length = 0;
				this.currentLinePos = 0;
			}
			this.FlushMessageQueue();
		}

		// Token: 0x06002D58 RID: 11608 RVA: 0x000CC05C File Offset: 0x000CA25C
		private void FlushMessageQueue()
		{
			while (this.messageQueue.Count > 0)
			{
				Queue obj = this.messageQueue;
				lock (obj)
				{
					if (this.messageQueue.Count > 0)
					{
						string data = (string)this.messageQueue.Dequeue();
						if (!this.cancelOperation)
						{
							this.userCallBack(data);
						}
					}
					continue;
				}
				break;
			}
		}

		// Token: 0x06002D59 RID: 11609 RVA: 0x000CC0D8 File Offset: 0x000CA2D8
		internal void WaitUtilEOF()
		{
			if (this.eofEvent != null)
			{
				this.eofEvent.WaitOne();
				this.eofEvent.Close();
				this.eofEvent = null;
			}
		}

		// Token: 0x040026F5 RID: 9973
		internal const int DefaultBufferSize = 1024;

		// Token: 0x040026F6 RID: 9974
		private const int MinBufferSize = 128;

		// Token: 0x040026F7 RID: 9975
		private Stream stream;

		// Token: 0x040026F8 RID: 9976
		private Encoding encoding;

		// Token: 0x040026F9 RID: 9977
		private Decoder decoder;

		// Token: 0x040026FA RID: 9978
		private byte[] byteBuffer;

		// Token: 0x040026FB RID: 9979
		private char[] charBuffer;

		// Token: 0x040026FC RID: 9980
		private int _maxCharsPerBuffer;

		// Token: 0x040026FD RID: 9981
		private Process process;

		// Token: 0x040026FE RID: 9982
		private UserCallBack userCallBack;

		// Token: 0x040026FF RID: 9983
		private bool cancelOperation;

		// Token: 0x04002700 RID: 9984
		private ManualResetEvent eofEvent;

		// Token: 0x04002701 RID: 9985
		private Queue messageQueue;

		// Token: 0x04002702 RID: 9986
		private StringBuilder sb;

		// Token: 0x04002703 RID: 9987
		private bool bLastCarriageReturn;

		// Token: 0x04002704 RID: 9988
		private int currentLinePos;
	}
}
