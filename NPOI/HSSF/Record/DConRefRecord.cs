using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000070 RID: 112
	public class DConRefRecord : StandardRecord
	{
		// Token: 0x06000279 RID: 633 RVA: 0x0000A6E4 File Offset: 0x000088E4
		public DConRefRecord(byte[] data)
		{
			int num = 0;
			if (LittleEndian.GetShort(data, num) != 81)
			{
				throw new RecordFormatException("incompatible sid.");
			}
			num += 2;
			num += 2;
			this.firstRow = LittleEndian.GetUShort(data, num);
			num += 2;
			this.lastRow = LittleEndian.GetUShort(data, num);
			num += 2;
			this.firstCol = (int)LittleEndian.GetUByte(data, num);
			num++;
			this.lastCol = (int)LittleEndian.GetUByte(data, num);
			num++;
			this.charCount = LittleEndian.GetUShort(data, num);
			num += 2;
			if (this.charCount < 2)
			{
				throw new RecordFormatException("Character count must be >= 2");
			}
			this.charType = (int)LittleEndian.GetUByte(data, num);
			num++;
			int num2 = this.charCount * ((this.charType & 1) + 1);
			this.path = LittleEndian.GetByteArray(data, num, num2);
			num += num2;
			if (this.path[0] == 2)
			{
				this._unused = LittleEndian.GetByteArray(data, num, this.charType + 1);
			}
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000A7D8 File Offset: 0x000089D8
		public DConRefRecord(RecordInputStream inStream)
		{
			if (inStream.Sid != 81)
			{
				throw new RecordFormatException("Wrong sid: " + inStream.Sid);
			}
			this.firstRow = inStream.ReadUShort();
			this.lastRow = inStream.ReadUShort();
			this.firstCol = inStream.ReadUByte();
			this.lastCol = inStream.ReadUByte();
			this.charCount = inStream.ReadUShort();
			this.charType = (inStream.ReadUByte() & 1);
			int num = this.charCount * (this.charType + 1);
			this.path = new byte[num];
			inStream.ReadFully(this.path);
			if (this.path[0] == 2)
			{
				this._unused = inStream.ReadRemainder();
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600027B RID: 635 RVA: 0x0000A89C File Offset: 0x00008A9C
		protected override int DataSize
		{
			get
			{
				int num = 9 + this.path.Length;
				if (this.path[0] == 2)
				{
					num += this._unused.Length;
				}
				return num;
			}
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000A8CC File Offset: 0x00008ACC
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.firstRow);
			out1.WriteShort(this.lastRow);
			out1.WriteByte(this.firstCol);
			out1.WriteByte(this.lastCol);
			out1.WriteShort(this.charCount);
			out1.WriteByte(this.charType);
			out1.Write(this.path);
			if (this.path[0] == 2)
			{
				out1.Write(this._unused);
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600027D RID: 637 RVA: 0x0000A944 File Offset: 0x00008B44
		public override short Sid
		{
			get
			{
				return 81;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000A948 File Offset: 0x00008B48
		public int FirstColumn
		{
			get
			{
				return this.firstCol;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600027F RID: 639 RVA: 0x0000A950 File Offset: 0x00008B50
		public int FirstRow
		{
			get
			{
				return this.firstRow;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000A958 File Offset: 0x00008B58
		public int LastColumn
		{
			get
			{
				return this.lastCol;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000281 RID: 641 RVA: 0x0000A960 File Offset: 0x00008B60
		public int LastRow
		{
			get
			{
				return this.lastRow;
			}
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000A968 File Offset: 0x00008B68
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[DCONREF]\n");
			stringBuilder.Append("    .ref\n");
			stringBuilder.Append("        .firstrow   = ").Append(this.firstRow).Append("\n");
			stringBuilder.Append("        .lastrow    = ").Append(this.lastRow).Append("\n");
			stringBuilder.Append("        .firstcol   = ").Append(this.firstCol).Append("\n");
			stringBuilder.Append("        .lastcol    = ").Append(this.lastCol).Append("\n");
			stringBuilder.Append("    .cch            = ").Append(this.charCount).Append("\n");
			stringBuilder.Append("    .stFile\n");
			stringBuilder.Append("        .h          = ").Append(this.charType).Append("\n");
			stringBuilder.Append("        .rgb        = ").Append(this.ReadablePath).Append("\n");
			stringBuilder.Append("[/DCONREF]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000AA98 File Offset: 0x00008C98
		public byte[] GetPath()
		{
			return Arrays.CopyOf(this.path, this.path.Length);
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0000AAB0 File Offset: 0x00008CB0
		public string ReadablePath
		{
			get
			{
				if (this.path != null)
				{
					int num = 1;
					while (this.path[num] < 32 && num < this.path.Length)
					{
						num++;
					}
					string @string = Encoding.UTF8.GetString(Arrays.CopyOfRange(this.path, num, this.path.Length));
					return @string.Replace("\u0003", "/");
				}
				return null;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000285 RID: 645 RVA: 0x0000AB17 File Offset: 0x00008D17
		public bool IsExternalRef
		{
			get
			{
				return this.path[0] == 1;
			}
		}

		// Token: 0x040001AF RID: 431
		public const short sid = 81;

		// Token: 0x040001B0 RID: 432
		private int firstRow;

		// Token: 0x040001B1 RID: 433
		private int lastRow;

		// Token: 0x040001B2 RID: 434
		private int firstCol;

		// Token: 0x040001B3 RID: 435
		private int lastCol;

		// Token: 0x040001B4 RID: 436
		private int charCount;

		// Token: 0x040001B5 RID: 437
		private int charType;

		// Token: 0x040001B6 RID: 438
		private byte[] path;

		// Token: 0x040001B7 RID: 439
		private byte[] _unused;
	}
}
