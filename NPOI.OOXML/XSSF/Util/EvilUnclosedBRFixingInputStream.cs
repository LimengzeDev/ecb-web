using System;
using System.Collections.Generic;
using System.IO;

namespace NPOI.XSSF.Util
{
	// Token: 0x02000097 RID: 151
	public class EvilUnclosedBRFixingInputStream : Stream
	{
		// Token: 0x060008D9 RID: 2265 RVA: 0x00022ABA File Offset: 0x00020CBA
		public EvilUnclosedBRFixingInputStream(Stream source)
		{
			this.source = source;
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x00022AC9 File Offset: 0x00020CC9
		public int Read()
		{
			return this.source.ReadByte();
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x00022AD8 File Offset: 0x00020CD8
		public override int Read(byte[] b, int off, int len)
		{
			int num = this.ReadFromSpare(b, off, len);
			int num2 = this.source.Read(b, off + num, len - num);
			int num3;
			if (num2 == -1 || num2 == 0)
			{
				num3 = num;
			}
			else
			{
				num3 = num + num2;
			}
			if (num3 > 0)
			{
				num3 = this.fixUp(b, off, num3);
			}
			return num3;
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x00022B20 File Offset: 0x00020D20
		public int Read(byte[] b)
		{
			return this.Read(b, 0, b.Length);
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x00022B30 File Offset: 0x00020D30
		private int ReadFromSpare(byte[] b, int offset, int len)
		{
			if (this.spare == null)
			{
				return 0;
			}
			if (len == 0)
			{
				throw new ArgumentException("Asked to read 0 bytes");
			}
			if (this.spare.Length <= len)
			{
				Array.Copy(this.spare, 0, b, offset, this.spare.Length);
				int result = this.spare.Length;
				this.spare = null;
				return result;
			}
			byte[] array = new byte[this.spare.Length - len];
			Array.Copy(this.spare, 0, b, offset, len);
			Array.Copy(this.spare, len, array, 0, array.Length);
			this.spare = array;
			return len;
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x00022BC0 File Offset: 0x00020DC0
		private void AddToSpare(byte[] b, int offset, int len, bool atTheEnd)
		{
			if (this.spare == null)
			{
				this.spare = new byte[len];
				Array.Copy(b, offset, this.spare, 0, len);
				return;
			}
			byte[] destinationArray = new byte[this.spare.Length + len];
			if (atTheEnd)
			{
				Array.Copy(this.spare, 0, destinationArray, 0, this.spare.Length);
				Array.Copy(b, offset, destinationArray, this.spare.Length, len);
			}
			else
			{
				Array.Copy(b, offset, destinationArray, 0, len);
				Array.Copy(this.spare, 0, destinationArray, len, this.spare.Length);
			}
			this.spare = destinationArray;
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x00022C58 File Offset: 0x00020E58
		private int fixUp(byte[] b, int offset, int read)
		{
			for (int i = 0; i < EvilUnclosedBRFixingInputStream.detect.Length - 1; i++)
			{
				int num = offset + read - 1 - i;
				if (num >= 0)
				{
					bool flag = true;
					int num2 = 0;
					while (num2 <= i && flag)
					{
						if (b[num + num2] != EvilUnclosedBRFixingInputStream.detect[num2])
						{
							flag = false;
						}
						num2++;
					}
					if (flag)
					{
						this.AddToSpare(b, num, i + 1, true);
						read--;
						read -= i;
						break;
					}
				}
			}
			List<int> list = new List<int>();
			for (int j = offset; j <= offset + read - EvilUnclosedBRFixingInputStream.detect.Length; j++)
			{
				bool flag2 = true;
				int num3 = 0;
				while (num3 < EvilUnclosedBRFixingInputStream.detect.Length && flag2)
				{
					if (b[j + num3] != EvilUnclosedBRFixingInputStream.detect[num3])
					{
						flag2 = false;
					}
					num3++;
				}
				if (flag2)
				{
					list.Add(j);
				}
			}
			if (list.Count == 0)
			{
				return read;
			}
			int num4 = offset + read + list.Count;
			int num5 = num4 - b.Length;
			if (num5 > 0)
			{
				int num6 = 0;
				foreach (int num7 in list)
				{
					if (num7 > offset + read - EvilUnclosedBRFixingInputStream.detect.Length - num5 - num6)
					{
						num5 = num4 - num7 - 1 - num6;
						break;
					}
					num6++;
				}
				this.AddToSpare(b, offset + read - num5, num5, false);
				read -= num5;
			}
			for (int k = list.Count - 1; k >= 0; k--)
			{
				int num8 = list[k];
				if (num8 < read + offset && num8 <= read - 3)
				{
					byte[] array = new byte[read - num8 - 3];
					Array.Copy(b, num8 + 3, array, 0, array.Length);
					b[num8 + 3] = 47;
					Array.Copy(array, 0, b, num8 + 4, array.Length);
					read++;
				}
			}
			return read;
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060008E0 RID: 2272 RVA: 0x00022E34 File Offset: 0x00021034
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060008E1 RID: 2273 RVA: 0x00022E37 File Offset: 0x00021037
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060008E2 RID: 2274 RVA: 0x00022E3A File Offset: 0x0002103A
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x00022E3D File Offset: 0x0002103D
		public override void Flush()
		{
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060008E4 RID: 2276 RVA: 0x00022E3F File Offset: 0x0002103F
		public override long Length
		{
			get
			{
				return this.source.Length;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060008E5 RID: 2277 RVA: 0x00022E4C File Offset: 0x0002104C
		// (set) Token: 0x060008E6 RID: 2278 RVA: 0x00022E59 File Offset: 0x00021059
		public override long Position
		{
			get
			{
				return this.source.Position;
			}
			set
			{
				this.source.Position = value;
			}
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x00022E67 File Offset: 0x00021067
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.source.Seek(offset, origin);
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x00022E76 File Offset: 0x00021076
		public override void SetLength(long value)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x00022E7D File Offset: 0x0002107D
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x040001FE RID: 510
		private Stream source;

		// Token: 0x040001FF RID: 511
		private byte[] spare;

		// Token: 0x04000200 RID: 512
		private static byte[] detect = new byte[]
		{
			60,
			98,
			114,
			62
		};
	}
}
