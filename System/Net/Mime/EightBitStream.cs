using System;
using System.IO;

namespace System.Net.Mime
{
	// Token: 0x02000243 RID: 579
	internal class EightBitStream : DelegatedStream, IEncodableStream
	{
		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x060015ED RID: 5613 RVA: 0x00071670 File Offset: 0x0006F870
		private WriteStateInfoBase WriteState
		{
			get
			{
				if (this.writeState == null)
				{
					this.writeState = new WriteStateInfoBase();
				}
				return this.writeState;
			}
		}

		// Token: 0x060015EE RID: 5614 RVA: 0x0007168B File Offset: 0x0006F88B
		internal EightBitStream(Stream stream) : base(stream)
		{
		}

		// Token: 0x060015EF RID: 5615 RVA: 0x00071694 File Offset: 0x0006F894
		internal EightBitStream(Stream stream, bool shouldEncodeLeadingDots) : this(stream)
		{
			this.shouldEncodeLeadingDots = shouldEncodeLeadingDots;
		}

		// Token: 0x060015F0 RID: 5616 RVA: 0x000716A4 File Offset: 0x0006F8A4
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0 || offset >= buffer.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (offset + count > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			IAsyncResult result;
			if (this.shouldEncodeLeadingDots)
			{
				this.EncodeLines(buffer, offset, count);
				result = base.BeginWrite(this.WriteState.Buffer, 0, this.WriteState.Length, callback, state);
			}
			else
			{
				result = base.BeginWrite(buffer, offset, count, callback, state);
			}
			return result;
		}

		// Token: 0x060015F1 RID: 5617 RVA: 0x0007172B File Offset: 0x0006F92B
		public override void EndWrite(IAsyncResult asyncResult)
		{
			base.EndWrite(asyncResult);
			this.WriteState.BufferFlushed();
		}

		// Token: 0x060015F2 RID: 5618 RVA: 0x00071740 File Offset: 0x0006F940
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0 || offset >= buffer.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (offset + count > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this.shouldEncodeLeadingDots)
			{
				this.EncodeLines(buffer, offset, count);
				base.Write(this.WriteState.Buffer, 0, this.WriteState.Length);
				this.WriteState.BufferFlushed();
				return;
			}
			base.Write(buffer, offset, count);
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x000717C8 File Offset: 0x0006F9C8
		private void EncodeLines(byte[] buffer, int offset, int count)
		{
			int num = offset;
			while (num < offset + count && num < buffer.Length)
			{
				if (buffer[num] == 13 && num + 1 < offset + count && buffer[num + 1] == 10)
				{
					this.WriteState.AppendCRLF(false);
					num++;
				}
				else if (this.WriteState.CurrentLineLength == 0 && buffer[num] == 46)
				{
					this.WriteState.Append(46);
					this.WriteState.Append(buffer[num]);
				}
				else
				{
					this.WriteState.Append(buffer[num]);
				}
				num++;
			}
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x00071852 File Offset: 0x0006FA52
		public int DecodeBytes(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x00071859 File Offset: 0x0006FA59
		public int EncodeBytes(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x00071860 File Offset: 0x0006FA60
		public Stream GetStream()
		{
			return this;
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x00071863 File Offset: 0x0006FA63
		public string GetEncodedString()
		{
			throw new NotImplementedException();
		}

		// Token: 0x040016EE RID: 5870
		private WriteStateInfoBase writeState;

		// Token: 0x040016EF RID: 5871
		private bool shouldEncodeLeadingDots;
	}
}
