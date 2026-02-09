using System;
using System.Text;
using NPOI.HSSF.Record;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.SS.Util
{
	// Token: 0x02000233 RID: 563
	public class CellRangeAddress : CellRangeAddressBase
	{
		// Token: 0x0600149A RID: 5274 RVA: 0x000378DA File Offset: 0x00035ADA
		public CellRangeAddress(int firstRow, int lastRow, int firstCol, int lastCol) : base(firstRow, lastRow, firstCol, lastCol)
		{
		}

		// Token: 0x0600149B RID: 5275 RVA: 0x000378E7 File Offset: 0x00035AE7
		public CellRangeAddress(RecordInputStream in1) : base(CellRangeAddress.ReadUShortAndCheck(in1), in1.ReadUShort(), in1.ReadUShort(), in1.ReadUShort())
		{
		}

		// Token: 0x0600149C RID: 5276 RVA: 0x00037907 File Offset: 0x00035B07
		private static int ReadUShortAndCheck(RecordInputStream in1)
		{
			if (in1.Remaining < CellRangeAddress.ENCODED_SIZE)
			{
				throw new Exception("Ran out of data readin1g CellRangeAddress");
			}
			return in1.ReadUShort();
		}

		// Token: 0x0600149D RID: 5277 RVA: 0x00037928 File Offset: 0x00035B28
		public int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutUShort(data, offset, base.FirstRow);
			LittleEndian.PutUShort(data, offset + 2, base.LastRow);
			LittleEndian.PutUShort(data, offset + 4, base.FirstColumn);
			LittleEndian.PutUShort(data, offset + 6, base.LastColumn);
			return CellRangeAddress.ENCODED_SIZE;
		}

		// Token: 0x0600149E RID: 5278 RVA: 0x00037974 File Offset: 0x00035B74
		public void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(base.FirstRow);
			out1.WriteShort(base.LastRow);
			out1.WriteShort(base.FirstColumn);
			out1.WriteShort(base.LastColumn);
		}

		// Token: 0x0600149F RID: 5279 RVA: 0x000379A8 File Offset: 0x00035BA8
		public string FormatAsString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			CellReference cellReference = new CellReference(base.FirstRow, base.FirstColumn);
			CellReference cellReference2 = new CellReference(base.LastRow, base.LastColumn);
			stringBuilder.Append(cellReference.FormatAsString());
			stringBuilder.Append(':');
			stringBuilder.Append(cellReference2.FormatAsString());
			return stringBuilder.ToString();
		}

		// Token: 0x060014A0 RID: 5280 RVA: 0x00037A08 File Offset: 0x00035C08
		public CellRangeAddress Copy()
		{
			return new CellRangeAddress(base.FirstRow, base.LastRow, base.FirstColumn, base.LastColumn);
		}

		// Token: 0x060014A1 RID: 5281 RVA: 0x00037A27 File Offset: 0x00035C27
		public static int GetEncodedSize(int numberOfItems)
		{
			return numberOfItems * CellRangeAddress.ENCODED_SIZE;
		}

		// Token: 0x04000927 RID: 2343
		public static int ENCODED_SIZE = 8;
	}
}
