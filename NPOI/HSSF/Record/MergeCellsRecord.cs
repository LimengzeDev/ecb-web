using System;
using System.Collections;
using System.Text;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200027B RID: 635
	public class MergeCellsRecord : StandardRecord, ICloneable
	{
		// Token: 0x060017C1 RID: 6081 RVA: 0x0005422C File Offset: 0x0005242C
		public MergeCellsRecord(CellRangeAddress[] regions, int startIndex, int numberOfRegions)
		{
			this._regions = regions;
			this._startIndex = startIndex;
			this._numberOfRegions = numberOfRegions;
		}

		// Token: 0x060017C2 RID: 6082 RVA: 0x0005424C File Offset: 0x0005244C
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

		// Token: 0x060017C3 RID: 6083 RVA: 0x00054297 File Offset: 0x00052497
		public IEnumerator GetEnumerator()
		{
			return this._regions.GetEnumerator();
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x060017C4 RID: 6084 RVA: 0x000542A4 File Offset: 0x000524A4
		// (set) Token: 0x060017C5 RID: 6085 RVA: 0x000542AD File Offset: 0x000524AD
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

		// Token: 0x060017C6 RID: 6086 RVA: 0x000542B4 File Offset: 0x000524B4
		public CellRangeAddress GetAreaAt(int index)
		{
			return this._regions[this._startIndex + index];
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x060017C7 RID: 6087 RVA: 0x000542C5 File Offset: 0x000524C5
		protected override int DataSize
		{
			get
			{
				return CellRangeAddressList.GetEncodedSize(this._numberOfRegions);
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x060017C8 RID: 6088 RVA: 0x000542D2 File Offset: 0x000524D2
		public override short Sid
		{
			get
			{
				return 229;
			}
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x000542DC File Offset: 0x000524DC
		public override void Serialize(ILittleEndianOutput out1)
		{
			int numberOfRegions = this._numberOfRegions;
			out1.WriteShort(numberOfRegions);
			for (int i = 0; i < this._numberOfRegions; i++)
			{
				this._regions[this._startIndex + i].Serialize(out1);
			}
		}

		// Token: 0x060017CA RID: 6090 RVA: 0x00054320 File Offset: 0x00052520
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

		// Token: 0x060017CB RID: 6091 RVA: 0x00054434 File Offset: 0x00052634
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

		// Token: 0x04000DD9 RID: 3545
		public const short sid = 229;

		// Token: 0x04000DDA RID: 3546
		private CellRangeAddress[] _regions;

		// Token: 0x04000DDB RID: 3547
		private int _startIndex;

		// Token: 0x04000DDC RID: 3548
		private int _numberOfRegions;
	}
}
