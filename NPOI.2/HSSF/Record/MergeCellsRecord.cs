using System;
using System.Collections;
using System.Text;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020000BF RID: 191
	public class MergeCellsRecord : Record, ICloneable
	{
		// Token: 0x06000656 RID: 1622 RVA: 0x0000E69A File Offset: 0x0000C89A
		public MergeCellsRecord(CellRangeAddress[] regions, int startIndex, int numberOfRegions)
		{
			this._regions = regions;
			this._startIndex = startIndex;
			this._numberOfRegions = numberOfRegions;
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x0000E6B8 File Offset: 0x0000C8B8
		public MergeCellsRecord(RecordInputStream in1)
		{
			int num = in1.ReadUShort();
			CellRangeAddress[] array = new CellRangeAddress[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = new CellRangeAddress(in1);
			}
			this._numberOfRegions = num;
			this._startIndex = 0;
			this._regions = array;
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x0000E703 File Offset: 0x0000C903
		public IEnumerator GetEnumerator()
		{
			return this._regions.GetEnumerator();
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x0000E710 File Offset: 0x0000C910
		// (set) Token: 0x0600065A RID: 1626 RVA: 0x0000E719 File Offset: 0x0000C919
		public short NumAreas
		{
			get
			{
				return (short)this._numberOfRegions;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x0000E720 File Offset: 0x0000C920
		public CellRangeAddress GetAreaAt(int index)
		{
			return this._regions[this._startIndex + index];
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x0000E731 File Offset: 0x0000C931
		public override int RecordSize
		{
			get
			{
				return 4 + CellRangeAddressList.GetEncodedSize(this._numberOfRegions);
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x0000E740 File Offset: 0x0000C940
		public override short Sid
		{
			get
			{
				return 229;
			}
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x0000E748 File Offset: 0x0000C948
		public override int Serialize(int offset, byte[] data)
		{
			int encodedSize = CellRangeAddressList.GetEncodedSize(this._numberOfRegions);
			LittleEndian.PutUShort(data, offset, 229);
			LittleEndian.PutUShort(data, offset + 2, encodedSize);
			int numberOfRegions = this._numberOfRegions;
			LittleEndian.PutUShort(data, offset + 4, numberOfRegions);
			int num = 6;
			for (int i = 0; i < this._numberOfRegions; i++)
			{
				num += this._regions[this._startIndex + i].Serialize(offset + num, data);
			}
			return 4 + encodedSize;
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x0000E7BC File Offset: 0x0000C9BC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[MERGEDCELLS]").Append("\n");
			stringBuilder.Append("     .numregions =").Append(this.NumAreas).Append("\n");
			for (int i = 0; i < this._numberOfRegions; i++)
			{
				CellRangeAddress cellRangeAddress = this._regions[this._startIndex + i];
				stringBuilder.Append("     .rowfrom    =").Append(cellRangeAddress.FirstRow).Append("\n");
				stringBuilder.Append("     .rowto      =").Append(cellRangeAddress.LastRow).Append("\n");
				stringBuilder.Append("     .colfrom    =").Append(cellRangeAddress.FirstColumn).Append("\n");
				stringBuilder.Append("     .colto      =").Append(cellRangeAddress.LastColumn).Append("\n");
			}
			stringBuilder.Append("[MERGEDCELLS]").Append("\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0000E8D0 File Offset: 0x0000CAD0
		public override object Clone()
		{
			int numberOfRegions = this._numberOfRegions;
			CellRangeAddress[] array = new CellRangeAddress[numberOfRegions];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = this._regions[this._startIndex + i].Copy();
			}
			return new MergeCellsRecord(array, 0, numberOfRegions);
		}

		// Token: 0x040002C8 RID: 712
		public const short sid = 229;

		// Token: 0x040002C9 RID: 713
		private CellRangeAddress[] _regions;

		// Token: 0x040002CA RID: 714
		private int _startIndex;

		// Token: 0x040002CB RID: 715
		private int _numberOfRegions;
	}
}
