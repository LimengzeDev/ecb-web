using System;
using System.Data.Common;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.SqlClient
{
	// Token: 0x020001F5 RID: 501
	internal sealed class SqlSequentialStream : Stream
	{
		// Token: 0x06001F27 RID: 7975 RVA: 0x000D942C File Offset: 0x000D882C
		internal SqlSequentialStream(SqlDataReader reader, int columnIndex)
		{
			this._reader = reader;
			this._columnIndex = columnIndex;
			this._currentTask = null;
			this._disposalTokenSource = new CancellationTokenSource();
			if (reader.Command != null && reader.Command.CommandTimeout != 0)
			{
				this._readTimeout = (int)Math.Min((long)reader.Command.CommandTimeout * 1000L, 2147483647L);
				return;
			}
			this._readTimeout = -1;
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06001F28 RID: 7976 RVA: 0x000D94A4 File Offset: 0x000D88A4
		public override bool CanRead
		{
			get
			{
				return this._reader != null && !this._reader.IsClosed;
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06001F29 RID: 7977 RVA: 0x000D94CC File Offset: 0x000D88CC
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06001F2A RID: 7978 RVA: 0x000D94DC File Offset: 0x000D88DC
		public override bool CanTimeout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06001F2B RID: 7979 RVA: 0x000D94EC File Offset: 0x000D88EC
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001F2C RID: 7980 RVA: 0x000D94FC File Offset: 0x000D88FC
		public override void Flush()
		{
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06001F2D RID: 7981 RVA: 0x000D950C File Offset: 0x000D890C
		public override long Length
		{
			get
			{
				throw ADP.NotSupported();
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06001F2E RID: 7982 RVA: 0x000D9520 File Offset: 0x000D8920
		// (set) Token: 0x06001F2F RID: 7983 RVA: 0x000D9534 File Offset: 0x000D8934
		public override long Position
		{
			get
			{
				throw ADP.NotSupported();
			}
			set
			{
				throw ADP.NotSupported();
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06001F30 RID: 7984 RVA: 0x000D9548 File Offset: 0x000D8948
		// (set) Token: 0x06001F31 RID: 7985 RVA: 0x000D955C File Offset: 0x000D895C
		public override int ReadTimeout
		{
			get
			{
				return this._readTimeout;
			}
			set
			{
				if (value > 0 || value == -1)
				{
					this._readTimeout = value;
					return;
				}
				throw ADP.ArgumentOutOfRange("value");
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06001F32 RID: 7986 RVA: 0x000D9584 File Offset: 0x000D8984
		internal int ColumnIndex
		{
			get
			{
				return this._columnIndex;
			}
		}

		// Token: 0x06001F33 RID: 7987 RVA: 0x000D9598 File Offset: 0x000D8998
		public override int Read(byte[] buffer, int offset, int count)
		{
			SqlSequentialStream.ValidateReadParameters(buffer, offset, count);
			if (!this.CanRead)
			{
				throw ADP.ObjectDisposed(this);
			}
			if (this._currentTask != null)
			{
				throw ADP.AsyncOperationPending();
			}
			int bytesInternalSequential;
			try
			{
				bytesInternalSequential = this._reader.GetBytesInternalSequential(this._columnIndex, buffer, offset, count, new long?((long)this._readTimeout));
			}
			catch (SqlException internalException)
			{
				throw ADP.ErrorReadingFromStream(internalException);
			}
			return bytesInternalSequential;
		}

		// Token: 0x06001F34 RID: 7988 RVA: 0x000D9618 File Offset: 0x000D8A18
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (!this.CanRead)
			{
				throw ADP.ObjectDisposed(this);
			}
			Task task = this.ReadAsync(buffer, offset, count, CancellationToken.None);
			if (callback != null)
			{
				task.ContinueWith(delegate(Task t)
				{
					callback(t);
				}, TaskScheduler.Default);
			}
			return task;
		}

		// Token: 0x06001F35 RID: 7989 RVA: 0x000D9674 File Offset: 0x000D8A74
		public override int EndRead(IAsyncResult asyncResult)
		{
			if (asyncResult == null)
			{
				throw ADP.ArgumentNull("asyncResult");
			}
			Task<int> task = (Task<int>)asyncResult;
			try
			{
				task.Wait();
			}
			catch (AggregateException ex)
			{
				throw ex.InnerException;
			}
			return task.Result;
		}

		// Token: 0x06001F36 RID: 7990 RVA: 0x000D96CC File Offset: 0x000D8ACC
		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			SqlSequentialStream.ValidateReadParameters(buffer, offset, count);
			TaskCompletionSource<int> completion = new TaskCompletionSource<int>();
			if (!this.CanRead)
			{
				completion.SetException(ADP.ExceptionWithStackTrace(ADP.ObjectDisposed(this)));
			}
			else
			{
				try
				{
					Task task = Interlocked.CompareExchange<Task>(ref this._currentTask, completion.Task, null);
					if (task != null)
					{
						completion.SetException(ADP.ExceptionWithStackTrace(ADP.AsyncOperationPending()));
					}
					else
					{
						CancellationTokenSource combinedTokenSource;
						if (!cancellationToken.CanBeCanceled)
						{
							combinedTokenSource = this._disposalTokenSource;
						}
						else
						{
							combinedTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, this._disposalTokenSource.Token);
						}
						int result = 0;
						Task<int> task2 = null;
						SqlDataReader reader = this._reader;
						if (reader != null && !cancellationToken.IsCancellationRequested && !this._disposalTokenSource.Token.IsCancellationRequested)
						{
							task2 = reader.GetBytesAsync(this._columnIndex, buffer, offset, count, this._readTimeout, combinedTokenSource.Token, out result);
						}
						if (task2 == null)
						{
							this._currentTask = null;
							if (cancellationToken.IsCancellationRequested)
							{
								completion.SetCanceled();
							}
							else if (!this.CanRead)
							{
								completion.SetException(ADP.ExceptionWithStackTrace(ADP.ObjectDisposed(this)));
							}
							else
							{
								completion.SetResult(result);
							}
							if (combinedTokenSource != this._disposalTokenSource)
							{
								combinedTokenSource.Dispose();
							}
						}
						else
						{
							task2.ContinueWith(delegate(Task<int> t)
							{
								this._currentTask = null;
								if (t.Status == TaskStatus.RanToCompletion && this.CanRead)
								{
									completion.SetResult(t.Result);
								}
								else if (t.Status == TaskStatus.Faulted)
								{
									if (t.Exception.InnerException is SqlException)
									{
										completion.SetException(ADP.ExceptionWithStackTrace(ADP.ErrorReadingFromStream(t.Exception.InnerException)));
									}
									else
									{
										completion.SetException(t.Exception.InnerException);
									}
								}
								else if (!this.CanRead)
								{
									completion.SetException(ADP.ExceptionWithStackTrace(ADP.ObjectDisposed(this)));
								}
								else
								{
									completion.SetCanceled();
								}
								if (combinedTokenSource != this._disposalTokenSource)
								{
									combinedTokenSource.Dispose();
								}
							}, TaskScheduler.Default);
						}
					}
				}
				catch (Exception exception)
				{
					completion.TrySetException(exception);
					Interlocked.CompareExchange<Task>(ref this._currentTask, null, completion.Task);
					throw;
				}
			}
			return completion.Task;
		}

		// Token: 0x06001F37 RID: 7991 RVA: 0x000D98C8 File Offset: 0x000D8CC8
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06001F38 RID: 7992 RVA: 0x000D98DC File Offset: 0x000D8CDC
		public override void SetLength(long value)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06001F39 RID: 7993 RVA: 0x000D98F0 File Offset: 0x000D8CF0
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06001F3A RID: 7994 RVA: 0x000D9904 File Offset: 0x000D8D04
		internal void SetClosed()
		{
			this._disposalTokenSource.Cancel();
			this._reader = null;
			Task currentTask = this._currentTask;
			if (currentTask != null)
			{
				((IAsyncResult)currentTask).AsyncWaitHandle.WaitOne();
			}
		}

		// Token: 0x06001F3B RID: 7995 RVA: 0x000D993C File Offset: 0x000D8D3C
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.SetClosed();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001F3C RID: 7996 RVA: 0x000D995C File Offset: 0x000D8D5C
		internal static void ValidateReadParameters(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw ADP.ArgumentNull("buffer");
			}
			if (offset < 0)
			{
				throw ADP.ArgumentOutOfRange("offset");
			}
			if (count < 0)
			{
				throw ADP.ArgumentOutOfRange("count");
			}
			try
			{
				if (checked(offset + count) > buffer.Length)
				{
					throw ExceptionBuilder.InvalidOffsetLength();
				}
			}
			catch (OverflowException)
			{
				throw ExceptionBuilder.InvalidOffsetLength();
			}
		}

		// Token: 0x0400119D RID: 4509
		private SqlDataReader _reader;

		// Token: 0x0400119E RID: 4510
		private int _columnIndex;

		// Token: 0x0400119F RID: 4511
		private Task _currentTask;

		// Token: 0x040011A0 RID: 4512
		private int _readTimeout;

		// Token: 0x040011A1 RID: 4513
		private CancellationTokenSource _disposalTokenSource;
	}
}
