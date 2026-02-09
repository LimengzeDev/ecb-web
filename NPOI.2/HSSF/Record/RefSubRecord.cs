using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000093 RID: 147
	public class RefSubRecord
	{
		// Token: 0x0600043D RID: 1085 RVA: 0x0000A964 File Offset: 0x00008B64
		public RefSubRecord(int extBookIndex, int firstSheetIndex, int lastSheetIndex)
		{
			this._extBookIndex = extBookIndex;
			this._firstSheetIndex = firstSheetIndex;
			this._lastSheetIndex = lastSheetIndex;
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0000A981 File Offset: 0x00008B81
		public RefSubRecord(RecordInputStream in1) : this((int)in1.ReadShort(), (int)in1.ReadShort(), (int)in1.ReadShort())
		{
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x0000A99B File Offset: 0x00008B9B
		public int ExtBookIndex
		{
			get
			{
				return this._extBookIndex;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x0000A9A3 File Offset: 0x00008BA3
		public int FirstSheetIndex
		{
			get
			{
				return this._firstSheetIndex;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x0000A9AB File Offset: 0x00008BAB
		public int LastSheetIndex
		{
			get
			{
				return this._lastSheetIndex;
			}
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0000A9B4 File Offset: 0x00008BB4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("extBook=").Append(this._extBookIndex);
			stringBuilder.Append(" firstSheet=").Append(this._firstSheetIndex);
			stringBuilder.Append(" lastSheet=").Append(this._lastSheetIndex);
			return stringBuilder.ToString();
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0000AA12 File Offset: 0x00008C12
		public void Serialize(int offset, byte[] data)
		{
			LittleEndian.PutUShort(data, offset, this._extBookIndex);
			LittleEndian.PutUShort(data, 2 + offset, this._firstSheetIndex);
			LittleEndian.PutUShort(data, 4 + offset, this._lastSheetIndex);
		}

		// Token: 0x040001F2 RID: 498
		public const int ENCODED_SIZE = 6;

		// Token: 0x040001F3 RID: 499
		private int _extBookIndex;

		// Token: 0x040001F4 RID: 500
		private int _firstSheetIndex;

		// Token: 0x040001F5 RID: 501
		private int _lastSheetIndex;
	}
}
