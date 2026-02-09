using System;
using System.Text;
using NPOI.HSSF.Record;
using NPOI.SS.Formula;
using NPOI.Util;

namespace NPOI.SS.Util
{
	// Token: 0x02000550 RID: 1360
	public class CellRangeAddress : CellRangeAddressBase
	{
		// Token: 0x06002DA8 RID: 11688 RVA: 0x00091712 File Offset: 0x0008F912
		public CellRangeAddress(int firstRow, int lastRow, int firstCol, int lastCol) : base(firstRow, lastRow, firstCol, lastCol)
		{
			if (lastRow < firstRow || lastCol < firstCol)
			{
				throw new ArgumentException("lastRow < firstRow || lastCol < firstCol");
			}
		}

		// Token: 0x06002DA9 RID: 11689 RVA: 0x00091733 File Offset: 0x0008F933
		public CellRangeAddress(RecordInputStream in1) : base(CellRangeAddress.ReadUShortAndCheck(in1), in1.ReadUShort(), in1.ReadUShort(), in1.ReadUShort())
		{
		}

		// Token: 0x06002DAA RID: 11690 RVA: 0x00091753 File Offset: 0x0008F953
		private static int ReadUShortAndCheck(RecordInputStream in1)
		{
			if (in1.Remaining < 8)
			{
				throw new RuntimeException("Ran out of data readin1g CellRangeAddress");
			}
			return in1.ReadUShort();
		}

		// Token: 0x06002DAB RID: 11691 RVA: 0x0009176F File Offset: 0x0008F96F
		public void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(base.FirstRow);
			out1.WriteShort(base.LastRow);
			out1.WriteShort(base.FirstColumn);
			out1.WriteShort(base.LastColumn);
		}

		// Token: 0x06002DAC RID: 11692 RVA: 0x000917A1 File Offset: 0x0008F9A1
		public string FormatAsString()
		{
			return this.FormatAsString(null, false);
		}

		// Token: 0x06002DAD RID: 11693 RVA: 0x000917AC File Offset: 0x0008F9AC
		public string FormatAsString(string sheetName, bool useAbsoluteAddress)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (sheetName != null)
			{
				stringBuilder.Append(SheetNameFormatter.Format(sheetName));
				stringBuilder.Append("!");
			}
			CellReference cellReference = new CellReference(base.FirstRow, base.FirstColumn, useAbsoluteAddress, useAbsoluteAddress);
			CellReference cellReference2 = new CellReference(base.LastRow, base.LastColumn, useAbsoluteAddress, useAbsoluteAddress);
			stringBuilder.Append(cellReference.FormatAsString());
			if (!cellReference.Equals(cellReference2) || base.IsFullColumnRange || base.IsFullRowRange)
			{
				stringBuilder.Append(':');
				stringBuilder.Append(cellReference2.FormatAsString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002DAE RID: 11694 RVA: 0x00091845 File Offset: 0x0008FA45
		public CellRangeAddress Copy()
		{
			return new CellRangeAddress(base.FirstRow, base.LastRow, base.FirstColumn, base.LastColumn);
		}

		// Token: 0x06002DAF RID: 11695 RVA: 0x00091864 File Offset: 0x0008FA64
		public static int GetEncodedSize(int numberOfItems)
		{
			return numberOfItems * 8;
		}

		// Token: 0x06002DB0 RID: 11696 RVA: 0x0009186C File Offset: 0x0008FA6C
		public static CellRangeAddress ValueOf(string reference)
		{
			int num = reference.IndexOf(":", StringComparison.Ordinal);
			CellReference cellReference;
			CellReference cellReference2;
			if (num == -1)
			{
				cellReference = new CellReference(reference);
				cellReference2 = cellReference;
			}
			else
			{
				cellReference = new CellReference(reference.Substring(0, num));
				cellReference2 = new CellReference(reference.Substring(num + 1));
			}
			return new CellRangeAddress(cellReference.Row, cellReference2.Row, (int)cellReference.Col, (int)cellReference2.Col);
		}

		// Token: 0x040016EF RID: 5871
		public const int ENCODED_SIZE = 8;
	}
}
