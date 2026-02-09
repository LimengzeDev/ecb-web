using System;
using System.IO;
using System.Threading;

namespace System.Net.Cache
{
	// Token: 0x0200031C RID: 796
	internal class ForwardingReadStream : BaseWrapperStream, ICloseEx
	{
		// Token: 0x06001C5B RID: 7259 RVA: 0x00086B23 File Offset: 0x00084D23
		internal ForwardingReadStream(Stream originalStream, Stream shadowStream, long bytesToSkip, bool throwOnWriteError) : base(originalStream)
		{
			if (!shadowStream.CanWrite)
			{
				throw new ArgumentException(SR.GetString("net_cache_shadowstream_not_writable"), "shadowStream");
			}
			this.m_ShadowStream = shadowStream;
			this.m_BytesToSkip = bytesToSkip;
			this.m_ThrowOnWriteError = throwOnWriteError;
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06001C5C RID: 7260 RVA: 0x00086B5F File Offset: 0x00084D5F
		public override bool CanRead
		{
			get
			{
				return base.WrappedStream.CanRead;
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06001C5D RID: 7261 RVA: 0x00086B6C File Offset: 0x00084D6C
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06001C5E RID: 7262 RVA: 0x00086B6F File Offset: 0x00084D6F
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06001C5F RID: 7263 RVA: 0x00086B72 File Offset: 0x00084D72
		public override long Length
		{
			get
			{
				return base.WrappedStream.Length - this.m_BytesToSkip;
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06001C60 RID: 7264 RVA: 0x00086B86 File Offset: 0x00084D86
		// (set) Token: 0x06001C61 RID: 7265 RVA: 0x00086B9A File Offset: 0x00084D9A
		public override long Position
		{
			get
			{
				return base.WrappedStream.Position - this.m_BytesToSkip;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("net_noseek"));
			}
		}

		// Token: 0x06001C62 RID: 7266 RVA: 0x00086BAB File Offset: 0x00084DAB
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x06001C63 RID: 7267 RVA: 0x00086BBC File Offset: 0x00084DBC
		public override void SetLength(long value)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x06001C64 RID: 7268 RVA: 0x00086BCD File Offset: 0x00084DCD
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x00086BDE File Offset: 0x00084DDE
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x00086BEF File Offset: 0x00084DEF
		public override void EndWrite(IAsyncResult asyncResult)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x00086C00 File Offset: 0x00084E00
		public override void Flush()
		{
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x00086C04 File Offset: 0x00084E04
		public override int Read(byte[] buffer, int offset, int count)
		{
			bool flag = false;
			int num = -1;
			if (Interlocked.Increment(ref this.m_ReadNesting) != 1)
			{
				throw new NotSupportedException(SR.GetString("net_io_invalidnestedcall", new object[]
				{
					"Read",
					"read"
				}));
			}
			int result;
			try
			{
				if (this.m_BytesToSkip != 0L)
				{
					byte[] array = new byte[4096];
					while (this.m_BytesToSkip != 0L)
					{
						int num2 = base.WrappedStream.Read(array, 0, (this.m_BytesToSkip < (long)array.Length) ? ((int)this.m_BytesToSkip) : array.Length);
						if (num2 == 0)
						{
							this.m_SeenReadEOF = true;
						}
						this.m_BytesToSkip -= (long)num2;
						if (!this.m_ShadowStreamIsDead)
						{
							this.m_ShadowStream.Write(array, 0, num2);
						}
					}
				}
				num = base.WrappedStream.Read(buffer, offset, count);
				if (num == 0)
				{
					this.m_SeenReadEOF = true;
				}
				if (this.m_ShadowStreamIsDead)
				{
					result = num;
				}
				else
				{
					flag = true;
					this.m_ShadowStream.Write(buffer, offset, num);
					result = num;
				}
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				if (!this.m_ShadowStreamIsDead)
				{
					this.m_ShadowStreamIsDead = true;
					try
					{
						if (this.m_ShadowStream is ICloseEx)
						{
							((ICloseEx)this.m_ShadowStream).CloseEx(CloseExState.Abort | CloseExState.Silent);
						}
						else
						{
							this.m_ShadowStream.Close();
						}
					}
					catch (Exception ex2)
					{
						if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
						{
							throw;
						}
					}
				}
				if (!flag || this.m_ThrowOnWriteError)
				{
					throw;
				}
				result = num;
			}
			finally
			{
				Interlocked.Decrement(ref this.m_ReadNesting);
			}
			return result;
		}

		// Token: 0x06001C69 RID: 7273 RVA: 0x00086DE8 File Offset: 0x00084FE8
		private void ReadCallback(IAsyncResult transportResult)
		{
			if (transportResult.CompletedSynchronously)
			{
				return;
			}
			ForwardingReadStream.InnerAsyncResult innerAsyncResult = transportResult.AsyncState as ForwardingReadStream.InnerAsyncResult;
			this.ReadComplete(transportResult);
		}

		// Token: 0x06001C6A RID: 7274 RVA: 0x00086E14 File Offset: 0x00085014
		private void ReadComplete(IAsyncResult transportResult)
		{
			for (;;)
			{
				ForwardingReadStream.InnerAsyncResult innerAsyncResult = transportResult.AsyncState as ForwardingReadStream.InnerAsyncResult;
				try
				{
					if (!innerAsyncResult.IsWriteCompletion)
					{
						innerAsyncResult.Count = base.WrappedStream.EndRead(transportResult);
						if (innerAsyncResult.Count == 0)
						{
							this.m_SeenReadEOF = true;
						}
						if (!this.m_ShadowStreamIsDead)
						{
							innerAsyncResult.IsWriteCompletion = true;
							transportResult = this.m_ShadowStream.BeginWrite(innerAsyncResult.Buffer, innerAsyncResult.Offset, innerAsyncResult.Count, this.m_ReadCallback, innerAsyncResult);
							if (transportResult.CompletedSynchronously)
							{
								continue;
							}
							break;
						}
					}
					else
					{
						this.m_ShadowStream.EndWrite(transportResult);
						innerAsyncResult.IsWriteCompletion = false;
					}
				}
				catch (Exception result)
				{
					if (innerAsyncResult.InternalPeekCompleted)
					{
						throw;
					}
					try
					{
						this.m_ShadowStreamIsDead = true;
						if (this.m_ShadowStream is ICloseEx)
						{
							((ICloseEx)this.m_ShadowStream).CloseEx(CloseExState.Abort | CloseExState.Silent);
						}
						else
						{
							this.m_ShadowStream.Close();
						}
					}
					catch (Exception ex)
					{
					}
					if (!innerAsyncResult.IsWriteCompletion || this.m_ThrowOnWriteError)
					{
						if (transportResult.CompletedSynchronously)
						{
							throw;
						}
						innerAsyncResult.InvokeCallback(result);
						break;
					}
				}
				try
				{
					if (this.m_BytesToSkip != 0L)
					{
						this.m_BytesToSkip -= (long)innerAsyncResult.Count;
						innerAsyncResult.Count = ((this.m_BytesToSkip < (long)innerAsyncResult.Buffer.Length) ? ((int)this.m_BytesToSkip) : innerAsyncResult.Buffer.Length);
						if (this.m_BytesToSkip == 0L)
						{
							transportResult = innerAsyncResult;
							innerAsyncResult = (innerAsyncResult.AsyncState as ForwardingReadStream.InnerAsyncResult);
						}
						transportResult = base.WrappedStream.BeginRead(innerAsyncResult.Buffer, innerAsyncResult.Offset, innerAsyncResult.Count, this.m_ReadCallback, innerAsyncResult);
						if (transportResult.CompletedSynchronously)
						{
							continue;
						}
					}
					else
					{
						innerAsyncResult.InvokeCallback(innerAsyncResult.Count);
					}
				}
				catch (Exception result2)
				{
					if (innerAsyncResult.InternalPeekCompleted)
					{
						throw;
					}
					try
					{
						this.m_ShadowStreamIsDead = true;
						if (this.m_ShadowStream is ICloseEx)
						{
							((ICloseEx)this.m_ShadowStream).CloseEx(CloseExState.Abort | CloseExState.Silent);
						}
						else
						{
							this.m_ShadowStream.Close();
						}
					}
					catch (Exception ex2)
					{
					}
					if (transportResult.CompletedSynchronously)
					{
						throw;
					}
					innerAsyncResult.InvokeCallback(result2);
				}
				break;
			}
		}

		// Token: 0x06001C6B RID: 7275 RVA: 0x0008704C File Offset: 0x0008524C
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (Interlocked.Increment(ref this.m_ReadNesting) != 1)
			{
				throw new NotSupportedException(SR.GetString("net_io_invalidnestedcall", new object[]
				{
					"BeginRead",
					"read"
				}));
			}
			IAsyncResult result;
			try
			{
				if (this.m_ReadCallback == null)
				{
					this.m_ReadCallback = new AsyncCallback(this.ReadCallback);
				}
				if (this.m_ShadowStreamIsDead && this.m_BytesToSkip == 0L)
				{
					result = base.WrappedStream.BeginRead(buffer, offset, count, callback, state);
				}
				else
				{
					ForwardingReadStream.InnerAsyncResult innerAsyncResult = new ForwardingReadStream.InnerAsyncResult(state, callback, buffer, offset, count);
					if (this.m_BytesToSkip != 0L)
					{
						ForwardingReadStream.InnerAsyncResult userState = innerAsyncResult;
						innerAsyncResult = new ForwardingReadStream.InnerAsyncResult(userState, null, new byte[4096], 0, (this.m_BytesToSkip < (long)buffer.Length) ? ((int)this.m_BytesToSkip) : buffer.Length);
					}
					IAsyncResult asyncResult = base.WrappedStream.BeginRead(innerAsyncResult.Buffer, innerAsyncResult.Offset, innerAsyncResult.Count, this.m_ReadCallback, innerAsyncResult);
					if (asyncResult.CompletedSynchronously)
					{
						this.ReadComplete(asyncResult);
					}
					result = innerAsyncResult;
				}
			}
			catch
			{
				Interlocked.Decrement(ref this.m_ReadNesting);
				throw;
			}
			return result;
		}

		// Token: 0x06001C6C RID: 7276 RVA: 0x0008716C File Offset: 0x0008536C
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
			ForwardingReadStream.InnerAsyncResult innerAsyncResult = asyncResult as ForwardingReadStream.InnerAsyncResult;
			if (innerAsyncResult == null && base.WrappedStream.EndRead(asyncResult) == 0)
			{
				this.m_SeenReadEOF = true;
			}
			bool flag = false;
			try
			{
				innerAsyncResult.InternalWaitForCompletion();
				if (innerAsyncResult.Result is Exception)
				{
					throw (Exception)innerAsyncResult.Result;
				}
				flag = true;
			}
			finally
			{
				if (!flag && !this.m_ShadowStreamIsDead)
				{
					this.m_ShadowStreamIsDead = true;
					if (this.m_ShadowStream is ICloseEx)
					{
						((ICloseEx)this.m_ShadowStream).CloseEx(CloseExState.Abort | CloseExState.Silent);
					}
					else
					{
						this.m_ShadowStream.Close();
					}
				}
			}
			return (int)innerAsyncResult.Result;
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x00087260 File Offset: 0x00085460
		protected sealed override void Dispose(bool disposing)
		{
			this.Dispose(disposing, CloseExState.Normal);
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x0008726C File Offset: 0x0008546C
		void ICloseEx.CloseEx(CloseExState closeState)
		{
			if (Interlocked.Increment(ref this._Disposed) == 1)
			{
				if (closeState == CloseExState.Silent)
				{
					try
					{
						int num = 0;
						int num2;
						while (num < ConnectStream.s_DrainingBuffer.Length && (num2 = this.Read(ConnectStream.s_DrainingBuffer, 0, ConnectStream.s_DrainingBuffer.Length)) > 0)
						{
							num += num2;
						}
					}
					catch (Exception ex)
					{
						if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
						{
							throw;
						}
					}
				}
				this.Dispose(true, closeState);
			}
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x000872EC File Offset: 0x000854EC
		protected virtual void Dispose(bool disposing, CloseExState closeState)
		{
			try
			{
				if (disposing)
				{
					try
					{
						ICloseEx closeEx = base.WrappedStream as ICloseEx;
						if (closeEx != null)
						{
							closeEx.CloseEx(closeState);
						}
						else
						{
							base.WrappedStream.Close();
						}
					}
					finally
					{
						if (!this.m_SeenReadEOF)
						{
							closeState |= CloseExState.Abort;
						}
						if (this.m_ShadowStream is ICloseEx)
						{
							((ICloseEx)this.m_ShadowStream).CloseEx(closeState);
						}
						else
						{
							this.m_ShadowStream.Close();
						}
					}
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06001C70 RID: 7280 RVA: 0x00087380 File Offset: 0x00085580
		public override bool CanTimeout
		{
			get
			{
				return base.WrappedStream.CanTimeout && this.m_ShadowStream.CanTimeout;
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06001C71 RID: 7281 RVA: 0x0008739C File Offset: 0x0008559C
		// (set) Token: 0x06001C72 RID: 7282 RVA: 0x000873AC File Offset: 0x000855AC
		public override int ReadTimeout
		{
			get
			{
				return base.WrappedStream.ReadTimeout;
			}
			set
			{
				Stream wrappedStream = base.WrappedStream;
				this.m_ShadowStream.ReadTimeout = value;
				wrappedStream.ReadTimeout = value;
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06001C73 RID: 7283 RVA: 0x000873D3 File Offset: 0x000855D3
		// (set) Token: 0x06001C74 RID: 7284 RVA: 0x000873E0 File Offset: 0x000855E0
		public override int WriteTimeout
		{
			get
			{
				return this.m_ShadowStream.WriteTimeout;
			}
			set
			{
				Stream wrappedStream = base.WrappedStream;
				this.m_ShadowStream.WriteTimeout = value;
				wrappedStream.WriteTimeout = value;
			}
		}

		// Token: 0x04001B7C RID: 7036
		private Stream m_ShadowStream;

		// Token: 0x04001B7D RID: 7037
		private int m_ReadNesting;

		// Token: 0x04001B7E RID: 7038
		private bool m_ShadowStreamIsDead;

		// Token: 0x04001B7F RID: 7039
		private AsyncCallback m_ReadCallback;

		// Token: 0x04001B80 RID: 7040
		private long m_BytesToSkip;

		// Token: 0x04001B81 RID: 7041
		private bool m_ThrowOnWriteError;

		// Token: 0x04001B82 RID: 7042
		private bool m_SeenReadEOF;

		// Token: 0x04001B83 RID: 7043
		private int _Disposed;

		// Token: 0x020007B8 RID: 1976
		private class InnerAsyncResult : LazyAsyncResult
		{
			// Token: 0x0600431A RID: 17178 RVA: 0x00118F02 File Offset: 0x00117102
			public InnerAsyncResult(object userState, AsyncCallback userCallback, byte[] buffer, int offset, int count) : base(null, userState, userCallback)
			{
				this.Buffer = buffer;
				this.Offset = offset;
				this.Count = count;
			}

			// Token: 0x04003436 RID: 13366
			public byte[] Buffer;

			// Token: 0x04003437 RID: 13367
			public int Offset;

			// Token: 0x04003438 RID: 13368
			public int Count;

			// Token: 0x04003439 RID: 13369
			public bool IsWriteCompletion;
		}
	}
}
