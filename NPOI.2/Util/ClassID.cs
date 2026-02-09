using System;
using System.Text;

namespace NPOI.Util
{
	// Token: 0x0200018F RID: 399
	public class ClassID
	{
		// Token: 0x06000ED3 RID: 3795 RVA: 0x00027317 File Offset: 0x00025517
		public ClassID(byte[] src, int offset)
		{
			this.Read(src, offset);
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x00027328 File Offset: 0x00025528
		public ClassID()
		{
			this.bytes = new byte[ClassID.LENGTH];
			for (int i = 0; i < ClassID.LENGTH; i++)
			{
				this.bytes[i] = 0;
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000ED5 RID: 3797 RVA: 0x00027364 File Offset: 0x00025564
		public int Length
		{
			get
			{
				return ClassID.LENGTH;
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x0002736B File Offset: 0x0002556B
		// (set) Token: 0x06000ED7 RID: 3799 RVA: 0x00027374 File Offset: 0x00025574
		public byte[] Bytes
		{
			get
			{
				return this.bytes;
			}
			set
			{
				for (int i = 0; i < this.bytes.Length; i++)
				{
					this.bytes[i] = value[i];
				}
			}
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x000273A0 File Offset: 0x000255A0
		public byte[] Read(byte[] src, int offset)
		{
			this.bytes = new byte[16];
			this.bytes[0] = src[3 + offset];
			this.bytes[1] = src[2 + offset];
			this.bytes[2] = src[1 + offset];
			this.bytes[3] = src[offset];
			this.bytes[4] = src[5 + offset];
			this.bytes[5] = src[4 + offset];
			this.bytes[6] = src[7 + offset];
			this.bytes[7] = src[6 + offset];
			for (int i = 8; i < 16; i++)
			{
				this.bytes[i] = src[i + offset];
			}
			return this.bytes;
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x00027440 File Offset: 0x00025640
		public void Write(byte[] dst, int offset)
		{
			if (dst.Length < 16)
			{
				throw new ArrayTypeMismatchException("Destination byte[] must have room for at least 16 bytes, but has a length of only " + dst.Length + ".");
			}
			dst[offset] = this.bytes[3];
			dst[1 + offset] = this.bytes[2];
			dst[2 + offset] = this.bytes[1];
			dst[3 + offset] = this.bytes[0];
			dst[4 + offset] = this.bytes[5];
			dst[5 + offset] = this.bytes[4];
			dst[6 + offset] = this.bytes[7];
			dst[7 + offset] = this.bytes[6];
			for (int i = 8; i < 16; i++)
			{
				dst[i + offset] = this.bytes[i];
			}
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x000274F4 File Offset: 0x000256F4
		public override bool Equals(object o)
		{
			if (o == null || !(o is ClassID))
			{
				return false;
			}
			ClassID classID = (ClassID)o;
			if (this.bytes.Length != classID.bytes.Length)
			{
				return false;
			}
			for (int i = 0; i < this.bytes.Length; i++)
			{
				if (this.bytes[i] != classID.bytes[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x00027551 File Offset: 0x00025751
		public override int GetHashCode()
		{
			return Encoding.UTF8.GetString(this.bytes).GetHashCode();
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x00027568 File Offset: 0x00025768
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(38);
			stringBuilder.Append('{');
			for (int i = 0; i < 16; i++)
			{
				stringBuilder.Append(HexDump.ToHex(this.bytes[i]));
				if (i == 3 || i == 5 || i == 7 || i == 9)
				{
					stringBuilder.Append('-');
				}
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x040005EF RID: 1519
		protected byte[] bytes;

		// Token: 0x040005F0 RID: 1520
		public static int LENGTH = 16;
	}
}
