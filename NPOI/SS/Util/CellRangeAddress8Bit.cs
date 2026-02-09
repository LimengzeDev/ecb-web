using System;
using NPOI.HSSF.Record;
using NPOI.Util;

namespace NPOI.SS.Util
{
	// Token: 0x02000551 RID: 1361
	public class CellRangeAddress8Bit : CellRangeAddressBase
	{
		// Token: 0x06002DB1 RID: 11697 RVA: 0x000918CF File Offset: 0x0008FACF
		public CellRangeAddress8Bit(int firstRow, int lastRow, int firstCol, int lastCol) : base(firstRow, lastRow, firstCol, lastCol)
		{
		}

		// Token: 0x06002DB2 RID: 11698 RVA: 0x000918DC File Offset: 0x0008FADC
		public CellRangeAddress8Bit(RecordInputStream in1) : base(CellRangeAddress8Bit.ReadUShortAndCheck(in1), in1.ReadUShort(), in1.ReadUByte(), in1.ReadUByte())
		{
		}

		// Token: 0x06002DB3 RID: 11699 RVA: 0x000918FC File Offset: 0x0008FAFC
		private static int ReadUShortAndCheck(RecordInputStream in1)
		{
			if (in1.Remaining < 6)
			{
				throw new Exception("Ran out of data reading CellRangeAddress");
			}
			return in1.ReadUShort();
		}

		// Token: 0x06002DB4 RID: 11700 RVA: 0x00091918 File Offset: 0x0008FB18
		public int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutUShort(data, offset, base.FirstRow);
			LittleEndian.PutUShort(data, offset + 2, base.LastRow);
			LittleEndian.PutByte(data, offset + 4, base.FirstColumn);
			LittleEndian.PutByte(data, offset + 5, base.LastColumn);
			return 6;
		}

		// Token: 0x06002DB5 RID: 11701 RVA: 0x00091955 File Offset: 0x0008FB55
		public void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(base.FirstRow);
			out1.WriteShort(base.LastRow);
			out1.WriteByte(base.FirstColumn);
			out1.WriteByte(base.LastColumn);
		}

		// Token: 0x06002DB6 RID: 11702 RVA: 0x00091987 File Offset: 0x0008FB87
		public CellRangeAddress8Bit Copy()
		{
			return new CellRangeAddress8Bit(base.FirstRow, base.LastRow, base.FirstColumn, base.LastColumn);
		}

		// Token: 0x06002DB7 RID: 11703 RVA: 0x000919A6 File Offset: 0x0008FBA6
		public static int GetEncodedSize(int numberOfItems)
		{
			return numberOfItems * 6;
		}

		// Token: 0x040016F0 RID: 5872
		public const int ENCODED_SIZE = 6;
	}
}
