using System;
using System.IO;
using System.Threading;

namespace System.Net.Cache
{
	// Token: 0x0200031B RID: 795
	internal class CombinedReadStream : BaseWrapperStream, ICloseEx
	{
		// Token: 0x06001C42 RID: 7234 RVA: 0x0008653C File Offset: 0x0008473C
		internal CombinedReadStream(Stream headStream, Stream tailStream) : base(tailStream)
		{
			this.m_HeadStream = headStream;
			this.m_HeadEOF = (headStream == Stream.Null);
		}

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06001C43 RID: 7235 RVA: 0x0008655A File Offset: 0x0008475A
		public override bool CanRead
		{
			get
			{
				if (!this.m_HeadEOF)
				{
					return this.m_HeadStream.CanRead;
				}
				return base.WrappedStream.CanRead;
			}
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06001C44 RID: 7236 RVA: 0x0008657B File Offset: 0x0008477B
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06001C45 RID: 7237 RVA: 0x0008657E File Offset: 0x0008477E
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06001C46 RID: 7238 RVA: 0x00086581 File Offset: 0x00084781
		public override long Length
		{
			get
			{
				return base.WrappedStream.Length + (this.m_HeadEOF ? this.m_HeadLength : this.m_HeadStream.Length);
			}
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06001C47 RID: 7239 RVA: 0x000865AA File Offset: 0x000847AA
		// (set) Token: 0x06001C48 RID: 7240 RVA: 0x000865D3 File Offset: 0x000847D3
		public override long Position
		{
			get
			{
				return base.WrappedStream.Position + (this.m_HeadEOF ? this.m_HeadLength : this.m_HeadStream.Position);
			}
			set
			{
				throw new NotSupportedException(SR.GetString("net_noseek"));
			}
		}

		// Token: 0x06001C49 RID: 7241 RVA: 0x000865E4 File Offset: 0x000847E4
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x06001C4A RID: 7242 RVA: 0x000865F5 File Offset: 0x000847F5
		public override void SetLength(long value)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x06001C4B RID: 7243 RVA: 0x00086606 File Offset: 0x00084806
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x06001C4C RID: 7244 RVA: 0x00086617 File Offset: 0x00084817
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x06001C4D RID: 7245 RVA: 0x00086628 File Offset: 0x00084828
		public override void EndWrite(IAsyncResult asyncResult)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x06001C4E RID: 7246 RVA: 0x00086639 File Offset: 0x00084839
		public override void Flush()
		{
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x0008663C File Offset: 0x0008483C
		public override int Read(byte[] buffer, int offset, int count)
		{
			int result;
			try
			{
				if (Interlocked.Increment(ref this.m_ReadNesting) != 1)
				{
					throw new NotSupportedException(SR.GetString("net_io_invalidnestedcall", new object[]
					{
						"Read",
						"read"
					}));
				}
				if (this.m_HeadEOF)
				{
					result = base.WrappedStream.Read(buffer, offset, count);
				}
				else
				{
					int num = this.m_HeadStream.Read(buffer, offset, count);
					this.m_HeadLength += (long)num;
					if (num == 0 && count != 0)
					{
						this.m_HeadEOF = true;
						this.m_HeadStream.Close();
						num = base.WrappedStream.Read(buffer, offset, count);
					}
					result = num;
				}
			}
			finally
			{
				Interlocked.Decrement(ref this.m_ReadNesting);
			}
			return result;
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x00086700 File Offset: 0x00084900
		private void ReadCallback(IAsyncResult transportResult)
		{
			if (transportResult.CompletedSynchronously)
			{
				return;
			}
			CombinedReadStream.InnerAsyncResult innerAsyncResult = transportResult.AsyncState as CombinedReadStream.InnerAsyncResult;
			try
			{
				int num;
				if (!this.m_HeadEOF)
				{
					num = this.m_HeadStream.EndRead(transportResult);
					this.m_HeadLength += (long)num;
				}
				else
				{
					num = base.WrappedStream.EndRead(transportResult);
				}
				if (!this.m_HeadEOF && num == 0 && innerAsyncResult.Count != 0)
				{
					this.m_HeadEOF = true;
					this.m_HeadStream.Close();
					IAsyncResult asyncResult = base.WrappedStream.BeginRead(innerAsyncResult.Buffer, innerAsyncResult.Offset, innerAsyncResult.Count, this.m_ReadCallback, innerAsyncResult);
					if (!asyncResult.CompletedSynchronously)
					{
						return;
					}
					num = base.WrappedStream.EndRead(asyncResult);
				}
				innerAsyncResult.Buffer = null;
				innerAsyncResult.InvokeCallback(num);
			}
			catch (Exception result)
			{
				if (innerAsyncResult.InternalPeekCompleted)
				{
					throw;
				}
				innerAsyncResult.InvokeCallback(result);
			}
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x000867F0 File Offset: 0x000849F0
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			IAsyncResult result;
			try
			{
				if (Interlocked.Increment(ref this.m_ReadNesting) != 1)
				{
					throw new NotSupportedException(SR.GetString("net_io_invalidnestedcall", new object[]
					{
						"BeginRead",
						"read"
					}));
				}
				if (this.m_ReadCallback == null)
				{
					this.m_ReadCallback = new AsyncCallback(this.ReadCallback);
				}
				if (this.m_HeadEOF)
				{
					result = base.WrappedStream.BeginRead(buffer, offset, count, callback, state);
				}
				else
				{
					CombinedReadStream.InnerAsyncResult innerAsyncResult = new CombinedReadStream.InnerAsyncResult(state, callback, buffer, offset, count);
					IAsyncResult asyncResult = this.m_HeadStream.BeginRead(buffer, offset, count, this.m_ReadCallback, innerAsyncResult);
					if (!asyncResult.CompletedSynchronously)
					{
						result = innerAsyncResult;
					}
					else
					{
						int num = this.m_HeadStream.EndRead(asyncResult);
						this.m_HeadLength += (long)num;
						if (num == 0 && innerAsyncResult.Count != 0)
						{
							this.m_HeadEOF = true;
							this.m_HeadStream.Close();
							result = base.WrappedStream.BeginRead(buffer, offset, count, callback, state);
						}
						else
						{
							innerAsyncResult.Buffer = null;
							innerAsyncResult.InvokeCallback(count);
							result = innerAsyncResult;
						}
					}
				}
			}
			catch
			{
				Interlocked.Decrement(ref this.m_ReadNesting);
				throw;
			}
			return result;
		}

		// Token: 0x06001C52 RID: 7250 RVA: 0x0008692C File Offset: 0x00084B2C
		public override int EndRead(IAsyncResult asyncResult)
		{
			if (Interlocked.Decrement(ref this.m_ReadNesting) != 0)
			{
				Interlocked.Increment(ref this.m_ReadNesting);
				throw new InvalidOperationException(SR.GetString("net_io_invalidendcall", new object[]
				{
					"EndRead"
				}));
			}
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			CombinedReadStream.InnerAsyncResult innerAsyncResult = asyncResult as CombinedReadStream.InnerAsyncResult;
			if (innerAsyncResult == null)
			{
				if (!this.m_HeadEOF)
				{
					return this.m_HeadStream.EndRead(asyncResult);
				}
				return base.WrappedStream.EndRead(asyncResult);
			}
			else
			{
				innerAsyncResult.InternalWaitForCompletion();
				if (innerAsyncResult.Result is Exception)
				{
					throw (Exception)innerAsyncResult.Result;
				}
				return (int)innerAsyncResult.Result;
			}
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x000869D5 File Offset: 0x00084BD5
		protected sealed override void Dispose(bool disposing)
		{
			this.Dispose(disposing, CloseExState.Normal);
		}

		// Token: 0x06001C54 RID: 7252 RVA: 0x000869DF File Offset: 0x00084BDF
		void ICloseEx.CloseEx(CloseExState closeState)
		{
			this.Dispose(true, closeState);
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x000869EC File Offset: 0x00084BEC
		protected virtual void Dispose(bool disposing, CloseExState closeState)
		{
			try
			{
				if (disposing)
				{
					try
					{
						if (!this.m_HeadEOF)
						{
							ICloseEx closeEx = this.m_HeadStream as ICloseEx;
							if (closeEx != null)
							{
								closeEx.CloseEx(closeState);
							}
							else
							{
								this.m_HeadStream.Close();
							}
						}
					}
					finally
					{
						ICloseEx closeEx2 = base.WrappedStream as ICloseEx;
						if (closeEx2 != null)
						{
							closeEx2.CloseEx(closeState);
						}
						else
						{
							base.WrappedStream.Close();
						}
					}
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06001C56 RID: 7254 RVA: 0x00086A74 File Offset: 0x00084C74
		public override bool CanTimeout
		{
			get
			{
				return base.WrappedStream.CanTimeout && this.m_HeadStream.CanTimeout;
			}
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06001C57 RID: 7255 RVA: 0x00086A90 File Offset: 0x00084C90
		// (set) Token: 0x06001C58 RID: 7256 RVA: 0x00086AB4 File Offset: 0x00084CB4
		public override int ReadTimeout
		{
			get
			{
				if (!this.m_HeadEOF)
				{
					return this.m_HeadStream.ReadTimeout;
				}
				return base.WrappedStream.ReadTimeout;
			}
			set
			{
				Stream wrappedStream = base.WrappedStream;
				this.m_HeadStream.ReadTimeout = value;
				wrappedStream.ReadTimeout = value;
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06001C59 RID: 7257 RVA: 0x00086ADB File Offset: 0x00084CDB
		// (set) Token: 0x06001C5A RID: 7258 RVA: 0x00086AFC File Offset: 0x00084CFC
		public override int WriteTimeout
		{
			get
			{
				if (!this.m_HeadEOF)
				{
					return this.m_HeadStream.WriteTimeout;
				}
				return base.WrappedStream.WriteTimeout;
			}
			set
			{
				Stream wrappedStream = base.WrappedStream;
				this.m_HeadStream.WriteTimeout = value;
				wrappedStream.WriteTimeout = value;
			}
		}

		// Token: 0x04001B77 RID: 7031
		private Stream m_HeadStream;

		// Token: 0x04001B78 RID: 7032
		private bool m_HeadEOF;

		// Token: 0x04001B79 RID: 7033
		private long m_HeadLength;

		// Token: 0x04001B7A RID: 7034
		private int m_ReadNesting;

		// Token: 0x04001B7B RID: 7035
		private AsyncCallback m_ReadCallback;

		// Token: 0x020007B7 RID: 1975
		private class InnerAsyncResult : LazyAsyncResult
		{
			// Token: 0x06004319 RID: 17177 RVA: 0x00118EE0 File Offset: 0x001170E0
			public InnerAsyncResult(object userState, AsyncCallback userCallback, byte[] buffer, int offset, int count) : base(null, userState, userCallback)
			{
				this.Buffer = buffer;
				this.Offset = offset;
				this.Count = count;
			}

			// Token: 0x04003433 RID: 13363
			public byte[] Buffer;

			// Token: 0x04003434 RID: 13364
			public int Offset;

			// Token: 0x04003435 RID: 13365
			public int Count;
		}
	}
}
