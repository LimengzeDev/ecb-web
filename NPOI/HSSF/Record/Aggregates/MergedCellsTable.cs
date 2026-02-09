using System;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.SS.Util;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x020001A3 RID: 419
	public class MergedCellsTable : RecordAggregate
	{
		// Token: 0x06000DC7 RID: 3527 RVA: 0x000360C0 File Offset: 0x000342C0
		public MergedCellsTable()
		{
			this._mergedRegions = new List<CellRangeAddress>();
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x000360D4 File Offset: 0x000342D4
		public void Read(RecordStream rs)
		{
			while (rs.PeekNextClass() == typeof(MergeCellsRecord))
			{
				MergeCellsRecord mergeCellsRecord = (MergeCellsRecord)rs.GetNext();
				int numAreas = (int)mergeCellsRecord.NumAreas;
				for (int i = 0; i < numAreas; i++)
				{
					this._mergedRegions.Add(mergeCellsRecord.GetAreaAt(i));
				}
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000DC9 RID: 3529 RVA: 0x0003612C File Offset: 0x0003432C
		public override int RecordSize
		{
			get
			{
				int count = this._mergedRegions.Count;
				if (count < 1)
				{
					return 0;
				}
				int num = count / 1027;
				int numberOfRanges = count % 1027;
				return num * (4 + CellRangeAddressList.GetEncodedSize(1027)) + 4 + CellRangeAddressList.GetEncodedSize(numberOfRanges);
			}
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x00036174 File Offset: 0x00034374
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			int count = this._mergedRegions.Count;
			if (count < 1)
			{
				return;
			}
			int num = count / 1027;
			int num2 = count % 1027;
			CellRangeAddress[] regions = this._mergedRegions.ToArray();
			for (int i = 0; i < num; i++)
			{
				int startIndex = i * 1027;
				rv.VisitRecord(new MergeCellsRecord(regions, startIndex, 1027));
			}
			if (num2 > 0)
			{
				int startIndex2 = num * 1027;
				rv.VisitRecord(new MergeCellsRecord(regions, startIndex2, num2));
			}
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x000361F8 File Offset: 0x000343F8
		public void AddRecords(MergeCellsRecord[] mcrs)
		{
			for (int i = 0; i < mcrs.Length; i++)
			{
				this.AddMergeCellsRecord(mcrs[i]);
			}
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x0003621C File Offset: 0x0003441C
		private void AddMergeCellsRecord(MergeCellsRecord mcr)
		{
			int numAreas = (int)mcr.NumAreas;
			for (int i = 0; i < numAreas; i++)
			{
				this._mergedRegions.Add(mcr.GetAreaAt(i));
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x0003624E File Offset: 0x0003444E
		public List<CellRangeAddress> MergedRegions
		{
			get
			{
				return this._mergedRegions;
			}
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x00036256 File Offset: 0x00034456
		public CellRangeAddress Get(int index)
		{
			this.CheckIndex(index);
			return this._mergedRegions[index];
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x0003626B File Offset: 0x0003446B
		public void Remove(int index)
		{
			this.CheckIndex(index);
			this._mergedRegions.RemoveAt(index);
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x00036280 File Offset: 0x00034480
		private void CheckIndex(int index)
		{
			if (index < 0 || index >= this._mergedRegions.Count)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Specified CF index ",
					index,
					" is outside the allowable range (0..",
					this._mergedRegions.Count - 1,
					")"
				}));
			}
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x000362E8 File Offset: 0x000344E8
		public void AddArea(int rowFrom, int colFrom, int rowTo, int colTo)
		{
			this._mergedRegions.Add(new CellRangeAddress(rowFrom, rowTo, colFrom, colTo));
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000DD2 RID: 3538 RVA: 0x000362FF File Offset: 0x000344FF
		public int NumberOfMergedRegions
		{
			get
			{
				return this._mergedRegions.Count;
			}
		}

		// Token: 0x04000831 RID: 2097
		private const int MAX_MERGED_REGIONS = 1027;

		// Token: 0x04000832 RID: 2098
		private List<CellRangeAddress> _mergedRegions;
	}
}
