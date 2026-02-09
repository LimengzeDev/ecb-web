using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace Ionic.Zlib
{
	// Token: 0x0200003E RID: 62
	public class ParallelDeflateOutputStream : Stream
	{
		// Token: 0x06000331 RID: 817 RVA: 0x00012B64 File Offset: 0x00010D64
		public ParallelDeflateOutputStream(Stream stream) : this(stream, CompressionLevel.Default, CompressionStrategy.Default, false)
		{
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00012B74 File Offset: 0x00010D74
		public ParallelDeflateOutputStream(Stream stream, CompressionLevel level) : this(stream, level, CompressionStrategy.Default, false)
		{
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00012B84 File Offset: 0x00010D84
		public ParallelDeflateOutputStream(Stream stream, bool leaveOpen) : this(stream, CompressionLevel.Default, CompressionStrategy.Default, leaveOpen)
		{
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00012B94 File Offset: 0x00010D94
		public ParallelDeflateOutputStream(Stream stream, CompressionLevel level, bool leaveOpen) : this(stream, CompressionLevel.Default, CompressionStrategy.Default, leaveOpen)
		{
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00012BA4 File Offset: 0x00010DA4
		public ParallelDeflateOutputStream(Stream stream, CompressionLevel level, CompressionStrategy strategy, bool leaveOpen)
		{
			this._compressLevel = level;
			this._leaveOpen = leaveOpen;
			this.Strategy = strategy;
			this.BuffersPerCore = 4;
			this._writingDone = new ManualResetEvent(false);
			this._sessionReset = new ManualResetEvent(false);
			this._outStream = stream;
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000336 RID: 822 RVA: 0x00012C28 File Offset: 0x00010E28
		// (set) Token: 0x06000337 RID: 823 RVA: 0x00012C48 File Offset: 0x00010E48
		public CompressionStrategy Strategy { get; private set; }

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000338 RID: 824 RVA: 0x00012C54 File Offset: 0x00010E54
		// (set) Token: 0x06000339 RID: 825 RVA: 0x00012C74 File Offset: 0x00010E74
		public int BuffersPerCore { get; set; }

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600033A RID: 826 RVA: 0x00012C80 File Offset: 0x00010E80
		// (set) Token: 0x0600033B RID: 827 RVA: 0x00012CA0 File Offset: 0x00010EA0
		public int BufferSize
		{
			get
			{
				return this._bufferSize;
			}
			set
			{
				if (value < 1024)
				{
					throw new ArgumentException();
				}
				this._bufferSize = value;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600033C RID: 828 RVA: 0x00012CD4 File Offset: 0x00010ED4
		public int Crc32
		{
			get
			{
				return this._Crc32;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600033D RID: 829 RVA: 0x00012CF4 File Offset: 0x00010EF4
		public long BytesProcessed
		{
			get
			{
				return this._totalBytesProcessed;
			}
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00012D14 File Offset: 0x00010F14
		private void _InitializePoolOfWorkItems()
		{
			this._pool = new List<WorkItem>();
			for (int i = 0; i < this.BuffersPerCore * Environment.ProcessorCount; i++)
			{
				this._pool.Add(new WorkItem(this._bufferSize, this._compressLevel, this.Strategy));
			}
			this._pc = this._pool.Count;
			for (int i = 0; i < this._pc; i++)
			{
				this._pool[i].index = i;
			}
			this._nextToFill = (this._nextToWrite = 0);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00012DC0 File Offset: 0x00010FC0
		private void _KickoffWriter()
		{
			if (!ThreadPool.QueueUserWorkItem(new WaitCallback(this._PerpetualWriterMethod)))
			{
				throw new Exception("Cannot enqueue writer thread.");
			}
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00012DF8 File Offset: 0x00010FF8
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._isClosed)
			{
				throw new NotSupportedException();
			}
			if (this._pendingException != null)
			{
				throw this._pendingException;
			}
			if (count != 0)
			{
				if (!this._firstWriteDone)
				{
					this._InitializePoolOfWorkItems();
					this._KickoffWriter();
					this._sessionReset.Set();
					this._firstWriteDone = true;
				}
				do
				{
					int index = this._nextToFill % this._pc;
					WorkItem workItem = this._pool[index];
					lock (workItem)
					{
						if (workItem.status == 0 || workItem.status == 6 || workItem.status == 1)
						{
							workItem.status = 1;
							int num = (workItem.buffer.Length - workItem.inputBytesAvailable > count) ? count : (workItem.buffer.Length - workItem.inputBytesAvailable);
							Array.Copy(buffer, offset, workItem.buffer, workItem.inputBytesAvailable, num);
							count -= num;
							offset += num;
							workItem.inputBytesAvailable += num;
							if (workItem.inputBytesAvailable == workItem.buffer.Length)
							{
								workItem.status = 2;
								this._nextToFill++;
								if (!ThreadPool.QueueUserWorkItem(new WaitCallback(this._DeflateOne), workItem))
								{
									throw new Exception("Cannot enqueue workitem");
								}
							}
						}
						else
						{
							int num2 = 0;
							while (workItem.status != 0 && workItem.status != 6 && workItem.status != 1)
							{
								num2++;
								Monitor.Pulse(workItem);
								Monitor.Wait(workItem);
								if (workItem.status == 0 || workItem.status == 6 || workItem.status == 1)
								{
								}
							}
						}
					}
				}
				while (count > 0);
			}
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0001304C File Offset: 0x0001124C
		public override void Flush()
		{
			this._Flush(false);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00013058 File Offset: 0x00011258
		private void _Flush(bool lastInput)
		{
			if (this._isClosed)
			{
				throw new NotSupportedException();
			}
			WorkItem workItem = this._pool[this._nextToFill % this._pc];
			lock (workItem)
			{
				if (workItem.status == 1)
				{
					workItem.status = 2;
					this._nextToFill++;
					if (lastInput)
					{
						this._noMoreInputForThisSegment = true;
					}
					if (!ThreadPool.QueueUserWorkItem(new WaitCallback(this._DeflateOne), workItem))
					{
						throw new Exception("Cannot enqueue workitem");
					}
				}
				else if (lastInput)
				{
					this._noMoreInputForThisSegment = true;
				}
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00013138 File Offset: 0x00011338
		public override void Close()
		{
			if (!this._isClosed)
			{
				this._Flush(true);
				WorkItem workItem = this._pool[this._nextToFill % this._pc];
				lock (workItem)
				{
					Monitor.PulseAll(workItem);
				}
				this._writingDone.WaitOne();
				if (!this._leaveOpen)
				{
					this._outStream.Close();
				}
				this._isClosed = true;
			}
		}

		// Token: 0x06000344 RID: 836 RVA: 0x000131D8 File Offset: 0x000113D8
		public new void Dispose()
		{
			this._isDisposed = true;
			this._pool = null;
			this._sessionReset.Set();
			this.Dispose(true);
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00013200 File Offset: 0x00011400
		protected override void Dispose(bool disposeManagedResources)
		{
			if (disposeManagedResources)
			{
				this._writingDone.Close();
				this._sessionReset.Close();
			}
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00013238 File Offset: 0x00011438
		public void Reset(Stream stream)
		{
			if (this._firstWriteDone)
			{
				if (this._noMoreInputForThisSegment)
				{
					this._writingDone.WaitOne();
					foreach (WorkItem workItem in this._pool)
					{
						workItem.status = 0;
					}
					this._noMoreInputForThisSegment = false;
					this._nextToFill = (this._nextToWrite = 0);
					this._totalBytesProcessed = 0L;
					this._Crc32 = 0;
					this._isClosed = false;
					this._writingDone.Reset();
				}
				this._outStream = stream;
				this._sessionReset.Set();
			}
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0001331C File Offset: 0x0001151C
		private void _PerpetualWriterMethod(object state)
		{
			try
			{
				ZlibCodec zlibCodec;
				for (;;)
				{
					this._sessionReset.WaitOne();
					if (this._isDisposed)
					{
						break;
					}
					this._sessionReset.Reset();
					CRC32 crc = new CRC32();
					do
					{
						WorkItem workItem = this._pool[this._nextToWrite % this._pc];
						lock (workItem)
						{
							if (this._noMoreInputForThisSegment)
							{
							}
							while (workItem.status != 4)
							{
								int num = 0;
								while (workItem.status != 4)
								{
									if (this._noMoreInputForThisSegment && this._nextToWrite == this._nextToFill)
									{
										break;
									}
									num++;
									Monitor.Pulse(workItem);
									Monitor.Wait(workItem);
									if (workItem.status == 4)
									{
									}
								}
								if (this._noMoreInputForThisSegment && this._nextToWrite == this._nextToFill)
								{
									goto IL_1A5;
								}
							}
							workItem.status = 5;
							this._outStream.Write(workItem.compressed, 0, workItem.compressedBytesAvailable);
							crc.Combine(workItem.crc, workItem.inputBytesAvailable);
							this._totalBytesProcessed += (long)workItem.inputBytesAvailable;
							this._nextToWrite++;
							workItem.inputBytesAvailable = 0;
							workItem.status = 6;
							Monitor.Pulse(workItem);
						}
						IL_1A5:
						if (this._noMoreInputForThisSegment)
						{
						}
					}
					while (!this._noMoreInputForThisSegment || this._nextToWrite != this._nextToFill);
					byte[] array = new byte[128];
					zlibCodec = new ZlibCodec();
					int num2 = zlibCodec.InitializeDeflate(this._compressLevel, false);
					zlibCodec.InputBuffer = null;
					zlibCodec.NextIn = 0;
					zlibCodec.AvailableBytesIn = 0;
					zlibCodec.OutputBuffer = array;
					zlibCodec.NextOut = 0;
					zlibCodec.AvailableBytesOut = array.Length;
					num2 = zlibCodec.Deflate(FlushType.Finish);
					if (num2 != 1 && num2 != 0)
					{
						goto Block_6;
					}
					if (array.Length - zlibCodec.AvailableBytesOut > 0)
					{
						this._outStream.Write(array, 0, array.Length - zlibCodec.AvailableBytesOut);
					}
					zlibCodec.EndDeflate();
					this._Crc32 = crc.Crc32Result;
					this._writingDone.Set();
				}
				return;
				Block_6:
				throw new Exception("deflating: " + zlibCodec.Message);
			}
			catch (Exception pendingException)
			{
				lock (this._eLock)
				{
					if (this._pendingException != null)
					{
						this._pendingException = pendingException;
					}
				}
			}
		}

		// Token: 0x06000348 RID: 840 RVA: 0x000136A0 File Offset: 0x000118A0
		private void _DeflateOne(object wi)
		{
			WorkItem workItem = (WorkItem)wi;
			try
			{
				int index = workItem.index;
				lock (workItem)
				{
					if (workItem.status != 2)
					{
						throw new InvalidOperationException();
					}
					CRC32 crc = new CRC32();
					crc.SlurpBlock(workItem.buffer, 0, workItem.inputBytesAvailable);
					this.DeflateOneSegment(workItem);
					workItem.status = 4;
					workItem.crc = crc.Crc32Result;
					Monitor.Pulse(workItem);
				}
			}
			catch (Exception pendingException)
			{
				lock (this._eLock)
				{
					if (this._pendingException != null)
					{
						this._pendingException = pendingException;
					}
				}
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x000137A0 File Offset: 0x000119A0
		private bool DeflateOneSegment(WorkItem workitem)
		{
			ZlibCodec compressor = workitem.compressor;
			compressor.ResetDeflate();
			compressor.NextIn = 0;
			compressor.AvailableBytesIn = workitem.inputBytesAvailable;
			compressor.NextOut = 0;
			compressor.AvailableBytesOut = workitem.compressed.Length;
			do
			{
				compressor.Deflate(FlushType.None);
			}
			while (compressor.AvailableBytesIn > 0 || compressor.AvailableBytesOut == 0);
			int num = compressor.Deflate(FlushType.Sync);
			workitem.compressedBytesAvailable = (int)compressor.TotalBytesOut;
			return true;
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00013830 File Offset: 0x00011A30
		[Conditional("Trace")]
		private void TraceOutput(ParallelDeflateOutputStream.TraceBits bits, string format, params object[] varParams)
		{
			if ((bits & this._DesiredTrace) != ParallelDeflateOutputStream.TraceBits.None)
			{
				lock (this._outputLock)
				{
					int hashCode = Thread.CurrentThread.GetHashCode();
					Console.ForegroundColor = hashCode % 8 + ConsoleColor.DarkGray;
					Console.Write("{0:000} PDOS ", hashCode);
					Console.WriteLine(format, varParams);
					Console.ResetColor();
				}
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x0600034B RID: 843 RVA: 0x000138B8 File Offset: 0x00011AB8
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600034C RID: 844 RVA: 0x000138D4 File Offset: 0x00011AD4
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600034D RID: 845 RVA: 0x000138F0 File Offset: 0x00011AF0
		public override bool CanWrite
		{
			get
			{
				return this._outStream.CanWrite;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600034E RID: 846 RVA: 0x00013914 File Offset: 0x00011B14
		public override long Length
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600034F RID: 847 RVA: 0x0001391C File Offset: 0x00011B1C
		// (set) Token: 0x06000350 RID: 848 RVA: 0x00013924 File Offset: 0x00011B24
		public override long Position
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0001392C File Offset: 0x00011B2C
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00013934 File Offset: 0x00011B34
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0001393C File Offset: 0x00011B3C
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400018E RID: 398
		private static readonly int IO_BUFFER_SIZE_DEFAULT = 65536;

		// Token: 0x0400018F RID: 399
		private List<WorkItem> _pool;

		// Token: 0x04000190 RID: 400
		private bool _leaveOpen;

		// Token: 0x04000191 RID: 401
		private Stream _outStream;

		// Token: 0x04000192 RID: 402
		private int _nextToFill;

		// Token: 0x04000193 RID: 403
		private int _nextToWrite;

		// Token: 0x04000194 RID: 404
		private int _bufferSize = ParallelDeflateOutputStream.IO_BUFFER_SIZE_DEFAULT;

		// Token: 0x04000195 RID: 405
		private ManualResetEvent _writingDone;

		// Token: 0x04000196 RID: 406
		private ManualResetEvent _sessionReset;

		// Token: 0x04000197 RID: 407
		private bool _noMoreInputForThisSegment;

		// Token: 0x04000198 RID: 408
		private object _outputLock = new object();

		// Token: 0x04000199 RID: 409
		private bool _isClosed;

		// Token: 0x0400019A RID: 410
		private bool _isDisposed;

		// Token: 0x0400019B RID: 411
		private bool _firstWriteDone;

		// Token: 0x0400019C RID: 412
		private int _pc;

		// Token: 0x0400019D RID: 413
		private int _Crc32;

		// Token: 0x0400019E RID: 414
		private long _totalBytesProcessed;

		// Token: 0x0400019F RID: 415
		private CompressionLevel _compressLevel;

		// Token: 0x040001A0 RID: 416
		private volatile Exception _pendingException;

		// Token: 0x040001A1 RID: 417
		private object _eLock = new object();

		// Token: 0x040001A2 RID: 418
		private ParallelDeflateOutputStream.TraceBits _DesiredTrace = ParallelDeflateOutputStream.TraceBits.Lifecycle | ParallelDeflateOutputStream.TraceBits.Session | ParallelDeflateOutputStream.TraceBits.Synch | ParallelDeflateOutputStream.TraceBits.WriterThread;

		// Token: 0x02000060 RID: 96
		[Flags]
		private enum TraceBits
		{
			// Token: 0x040002F4 RID: 756
			None = 0,
			// Token: 0x040002F5 RID: 757
			Write = 1,
			// Token: 0x040002F6 RID: 758
			WriteBegin = 2,
			// Token: 0x040002F7 RID: 759
			WriteDone = 4,
			// Token: 0x040002F8 RID: 760
			WriteWait = 8,
			// Token: 0x040002F9 RID: 761
			Flush = 16,
			// Token: 0x040002FA RID: 762
			Compress = 32,
			// Token: 0x040002FB RID: 763
			Fill = 64,
			// Token: 0x040002FC RID: 764
			Lifecycle = 128,
			// Token: 0x040002FD RID: 765
			Session = 256,
			// Token: 0x040002FE RID: 766
			Synch = 512,
			// Token: 0x040002FF RID: 767
			WriterThread = 1024
		}
	}
}
