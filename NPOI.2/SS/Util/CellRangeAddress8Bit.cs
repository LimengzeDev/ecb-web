using System;
using NPOI.HSSF.Record;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.SS.Util
{
	// Token: 0x020000ED RID: 237
	public class CellRangeAddress8Bit : CellRangeAddressBase
	{
		// Token: 0x06000824 RID: 2084 RVA: 0x00012C5A File Offset: 0x00010E5A
		public CellRangeAddress8Bit(int firstRow, int lastRow, int firstCol, int lastCol) : base(firstRow, lastRow, firstCol, lastCol)
		{
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00012C67 File Offset: 0x00010E67
		public CellRangeAddress8Bit(RecordInputStream in1) : base(CellRangeAddress8Bit.ReadUShortAndCheck(in1), in1.ReadUShort(), in1.ReadUByte(), in1.ReadUByte())
		{
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x00012C87 File Offset: 0x00010E87
		private static int ReadUShortAndCheck(RecordInputStream in1)
		{
			if (in1.Remaining < CellRangeAddress8Bit.ENCODED_SIZE)
			{
				throw new Exception("Ran out of data reading CellRangeAddress");
			}
			return in1.ReadUShort();
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x00012CA8 File Offset: 0x00010EA8
		public int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutUShort(data, offset, base.FirstRow);
			LittleEndian.PutUShort(data, offset + 2, base.LastRow);
			LittleEndian.PutByte(data, offset + 4, base.FirstColumn);
			LittleEndian.PutByte(data, offset + 5, base.LastColumn);
			return CellRangeAddress8Bit.ENCODED_SIZE;
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00012CF4 File Offset: 0x00010EF4
		public void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(base.FirstRow);
			out1.WriteShort(base.LastRow);
			out1.WriteByte(base.FirstColumn);
			out1.WriteByte(base.LastColumn);
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x00012D26 File Offset: 0x00010F26
		public CellRangeAddress8Bit Copy()
		{
			return new CellRangeAddress8Bit(base.FirstRow, base.LastRow, base.FirstColumn, base.LastColumn);
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x00012D45 File Offset: 0x00010F45
		public static int GetEncodedSize(int numberOfItems)
		{
			return numberOfItems * CellRangeAddress8Bit.ENCODED_SIZE;
		}

		// Token: 0x04000357 RID: 855
		public static int ENCODED_SIZE = 6;
	}
}
