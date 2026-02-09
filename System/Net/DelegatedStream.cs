using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net
{
	// Token: 0x02000227 RID: 551
	internal class DelegatedStream : Stream
	{
		// Token: 0x06001436 RID: 5174 RVA: 0x0006B3A4 File Offset: 0x000695A4
		protected DelegatedStream()
		{
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x0006B3AC File Offset: 0x000695AC
		protected DelegatedStream(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.stream = stream;
			this.netStream = (stream as NetworkStream);
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06001438 RID: 5176 RVA: 0x0006B3D5 File Offset: 0x000695D5
		protected Stream BaseStream
		{
			get
			{
				return this.stream;
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06001439 RID: 5177 RVA: 0x0006B3DD File Offset: 0x000695DD
		public override bool CanRead
		{
			get
			{
				return this.stream.CanRead;
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x0600143A RID: 5178 RVA: 0x0006B3EA File Offset: 0x000695EA
		public override bool CanSeek
		{
			get
			{
				return this.stream.CanSeek;
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x0600143B RID: 5179 RVA: 0x0006B3F7 File Offset: 0x000695F7
		public override bool CanWrite
		{
			get
			{
				return this.stream.CanWrite;
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x0600143C RID: 5180 RVA: 0x0006B404 File Offset: 0x00069604
		public override long Length
		{
			get
			{
				if (!this.CanSeek)
				{
					throw new NotSupportedException(SR.GetString("SeekNotSupported"));
				}
				return this.stream.Length;
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x0600143D RID: 5181 RVA: 0x0006B429 File Offset: 0x00069629
		// (set) Token: 0x0600143E RID: 5182 RVA: 0x0006B44E File Offset: 0x0006964E
		public override long Position
		{
			get
			{
				if (!this.CanSeek)
				{
					throw new NotSupportedException(SR.GetString("SeekNotSupported"));
				}
				return this.stream.Position;
			}
			set
			{
				if (!this.CanSeek)
				{
					throw new NotSupportedException(SR.GetString("SeekNotSupported"));
				}
				this.stream.Position = value;
			}
		}

		// Token: 0x0600143F RID: 5183 RVA: 0x0006B474 File Offset: 0x00069674
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (!this.CanRead)
			{
				throw new NotSupportedException(SR.GetString("ReadNotSupported"));
			}
			IAsyncResult result;
			if (this.netStream != null)
			{
				result = this.netStream.UnsafeBeginRead(buffer, offset, count, callback, state);
			}
			else
			{
				result = this.stream.BeginRead(buffer, offset, count, callback, state);
			}
			return result;
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x0006B4CC File Offset: 0x000696CC
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (!this.CanWrite)
			{
				throw new NotSupportedException(SR.GetString("WriteNotSupported"));
			}
			IAsyncResult result;
			if (this.netStream != null)
			{
				result = this.netStream.UnsafeBeginWrite(buffer, offset, count, callback, state);
			}
			else
			{
				result = this.stream.BeginWrite(buffer, offset, count, callback, state);
			}
			return result;
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x0006B524 File Offset: 0x00069724
		public override void Close()
		{
			this.stream.Close();
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x0006B534 File Offset: 0x00069734
		public override int EndRead(IAsyncResult asyncResult)
		{
			if (!this.CanRead)
			{
				throw new NotSupportedException(SR.GetString("ReadNotSupported"));
			}
			return this.stream.EndRead(asyncResult);
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x0006B567 File Offset: 0x00069767
		public override void EndWrite(IAsyncResult asyncResult)
		{
			if (!this.CanWrite)
			{
				throw new NotSupportedException(SR.GetString("WriteNotSupported"));
			}
			this.stream.EndWrite(asyncResult);
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x0006B58D File Offset: 0x0006978D
		public override void Flush()
		{
			this.stream.Flush();
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x0006B59A File Offset: 0x0006979A
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return this.stream.FlushAsync(cancellationToken);
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x0006B5A8 File Offset: 0x000697A8
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (!this.CanRead)
			{
				throw new NotSupportedException(SR.GetString("ReadNotSupported"));
			}
			return this.stream.Read(buffer, offset, count);
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x0006B5DD File Offset: 0x000697DD
		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			if (!this.CanRead)
			{
				throw new NotSupportedException(SR.GetString("ReadNotSupported"));
			}
			return this.stream.ReadAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x0006B608 File Offset: 0x00069808
		public override long Seek(long offset, SeekOrigin origin)
		{
			if (!this.CanSeek)
			{
				throw new NotSupportedException(SR.GetString("SeekNotSupported"));
			}
			return this.stream.Seek(offset, origin);
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x0006B63C File Offset: 0x0006983C
		public override void SetLength(long value)
		{
			if (!this.CanSeek)
			{
				throw new NotSupportedException(SR.GetString("SeekNotSupported"));
			}
			this.stream.SetLength(value);
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x0006B662 File Offset: 0x00069862
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (!this.CanWrite)
			{
				throw new NotSupportedException(SR.GetString("WriteNotSupported"));
			}
			this.stream.Write(buffer, offset, count);
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x0006B68A File Offset: 0x0006988A
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			if (!this.CanWrite)
			{
				throw new NotSupportedException(SR.GetString("WriteNotSupported"));
			}
			return this.stream.WriteAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x0400160E RID: 5646
		private Stream stream;

		// Token: 0x0400160F RID: 5647
		private NetworkStream netStream;
	}
}
