using System;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.SS.Util;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x020002AB RID: 683
	public class MergedCellsTable : RecordAggregate, IDisposable
	{
		// Token: 0x060018AC RID: 6316 RVA: 0x000453B5 File Offset: 0x000435B5
		public MergedCellsTable()
		{
			this._mergedRegions = new List<CellRangeAddress>();
		}

		// Token: 0x060018AD RID: 6317 RVA: 0x000453C8 File Offset: 0x000435C8
		public override void Dispose()
		{
			this._mergedRegions = null;
		}

		// Token: 0x060018AE RID: 6318 RVA: 0x000453D4 File Offset: 0x000435D4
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

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x060018AF RID: 6319 RVA: 0x00045428 File Offset: 0x00043628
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

		// Token: 0x060018B0 RID: 6320 RVA: 0x00045470 File Offset: 0x00043670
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

		// Token: 0x060018B1 RID: 6321 RVA: 0x000454F4 File Offset: 0x000436F4
		public void AddRecords(MergeCellsRecord[] mcrs)
		{
			for (int i = 0; i < mcrs.Length; i++)
			{
				this.AddMergeCellsRecord(mcrs[i]);
			}
		}

		// Token: 0x060018B2 RID: 6322 RVA: 0x00045518 File Offset: 0x00043718
		private void AddMergeCellsRecord(MergeCellsRecord mcr)
		{
			int numAreas = (int)mcr.NumAreas;
			for (int i = 0; i < numAreas; i++)
			{
				this._mergedRegions.Add(mcr.GetAreaAt(i));
			}
		}

		// Token: 0x060018B3 RID: 6323 RVA: 0x0004554A File Offset: 0x0004374A
		public IEnumerator<CellRangeAddress> GetEnumerator()
		{
			return this._mergedRegions.GetEnumerator();
		}

		// Token: 0x060018B4 RID: 6324 RVA: 0x0004555C File Offset: 0x0004375C
		public CellRangeAddress Get(int index)
		{
			this.CheckIndex(index);
			return this._mergedRegions[index];
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x00045571 File Offset: 0x00043771
		public void Remove(int index)
		{
			this.CheckIndex(index);
			this._mergedRegions.RemoveAt(index);
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x00045588 File Offset: 0x00043788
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

		// Token: 0x060018B7 RID: 6327 RVA: 0x000455F0 File Offset: 0x000437F0
		public void AddArea(int rowFrom, int colFrom, int rowTo, int colTo)
		{
			this._mergedRegions.Add(new CellRangeAddress(rowFrom, rowTo, colFrom, colTo));
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x060018B8 RID: 6328 RVA: 0x00045607 File Offset: 0x00043807
		public int NumberOfMergedRegions
		{
			get
			{
				return this._mergedRegions.Count;
			}
		}

		// Token: 0x04000BD5 RID: 3029
		private const int MAX_MERGED_REGIONS = 1027;

		// Token: 0x04000BD6 RID: 3030
		private List<CellRangeAddress> _mergedRegions;
	}
}
