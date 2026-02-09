using System;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x02000306 RID: 774
	public class BlockingInputStream : Stream
	{
		// Token: 0x06001D0C RID: 7436 RVA: 0x00066597 File Offset: 0x00064797
		public BlockingInputStream(Stream stream)
		{
			this.stream = stream;
		}

		// Token: 0x06001D0D RID: 7437 RVA: 0x000665A6 File Offset: 0x000647A6
		public int Available()
		{
			return (int)(this.stream.Length - this.stream.Position);
		}

		// Token: 0x06001D0E RID: 7438 RVA: 0x000665C0 File Offset: 0x000647C0
		public void close()
		{
			this.stream.Close();
		}

		// Token: 0x06001D0F RID: 7439 RVA: 0x000665CD File Offset: 0x000647CD
		public void Mark(int readLimit)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001D10 RID: 7440 RVA: 0x000665D4 File Offset: 0x000647D4
		public bool MarkSupported()
		{
			return false;
		}

		// Token: 0x06001D11 RID: 7441 RVA: 0x000665D7 File Offset: 0x000647D7
		public int Read()
		{
			return this.stream.ReadByte();
		}

		// Token: 0x06001D12 RID: 7442 RVA: 0x000665E4 File Offset: 0x000647E4
		public int Read(byte[] bf)
		{
			int i = 0;
			int num = 4611;
			while (i < bf.Length)
			{
				num = this.stream.ReadByte();
				if (num == -1)
				{
					break;
				}
				bf[i++] = (byte)num;
			}
			if (i == 0 && num == -1)
			{
				return -1;
			}
			return i;
		}

		// Token: 0x06001D13 RID: 7443 RVA: 0x00066624 File Offset: 0x00064824
		public override int Read(byte[] bf, int s, int l)
		{
			return this.stream.Read(bf, s, l);
		}

		// Token: 0x06001D14 RID: 7444 RVA: 0x00066634 File Offset: 0x00064834
		public void Reset()
		{
			this.stream.Seek(0L, SeekOrigin.Begin);
		}

		// Token: 0x06001D15 RID: 7445 RVA: 0x00066645 File Offset: 0x00064845
		public long Skip(long n)
		{
			return this.stream.Seek(n, SeekOrigin.Begin);
		}

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06001D16 RID: 7446 RVA: 0x00066654 File Offset: 0x00064854
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06001D17 RID: 7447 RVA: 0x00066657 File Offset: 0x00064857
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06001D18 RID: 7448 RVA: 0x0006665A File Offset: 0x0006485A
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001D19 RID: 7449 RVA: 0x0006665D File Offset: 0x0006485D
		public override void Flush()
		{
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06001D1A RID: 7450 RVA: 0x0006665F File Offset: 0x0006485F
		public override long Length
		{
			get
			{
				return this.stream.Length;
			}
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06001D1B RID: 7451 RVA: 0x0006666C File Offset: 0x0006486C
		// (set) Token: 0x06001D1C RID: 7452 RVA: 0x00066679 File Offset: 0x00064879
		public override long Position
		{
			get
			{
				return this.stream.Position;
			}
			set
			{
				this.stream.Position = value;
			}
		}

		// Token: 0x06001D1D RID: 7453 RVA: 0x00066687 File Offset: 0x00064887
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.stream.Seek(offset, origin);
		}

		// Token: 0x06001D1E RID: 7454 RVA: 0x00066696 File Offset: 0x00064896
		public override void SetLength(long value)
		{
			this.stream.SetLength(value);
		}

		// Token: 0x06001D1F RID: 7455 RVA: 0x000666A4 File Offset: 0x000648A4
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400108A RID: 4234
		protected Stream stream;
	}
}
