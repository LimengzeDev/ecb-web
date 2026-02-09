using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;
using NPOI.SS.Util;

namespace NPOI.HSSF.Model
{
	// Token: 0x02000153 RID: 339
	public class RowBlocksReader
	{
		// Token: 0x06000CB1 RID: 3249 RVA: 0x0001F748 File Offset: 0x0001D948
		public RowBlocksReader(RecordStream rs)
		{
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			ArrayList arrayList3 = new ArrayList();
			ArrayList arrayList4 = new ArrayList();
			ArrayList arrayList5 = new ArrayList();
			List<CellReference> list = new List<CellReference>();
			Record record = null;
			while (!RecordOrderer.IsEndOfRowBlock(rs.PeekNextSid()))
			{
				if (!rs.HasNext())
				{
					throw new InvalidOperationException("Failed to find end of row/cell records");
				}
				Record next = rs.GetNext();
				short sid = next.Sid;
				ArrayList arrayList6;
				if (sid <= 545)
				{
					if (sid != 229)
					{
						if (sid != 545)
						{
							goto IL_D5;
						}
						arrayList6 = arrayList3;
					}
					else
					{
						arrayList6 = arrayList5;
					}
				}
				else if (sid != 566)
				{
					if (sid != 1212)
					{
						goto IL_D5;
					}
					arrayList6 = arrayList2;
					if (!(record is FormulaRecord))
					{
						throw new Exception("Shared formula record should follow a FormulaRecord");
					}
					FormulaRecord formulaRecord = (FormulaRecord)record;
					list.Add(new CellReference(formulaRecord.Row, formulaRecord.Column));
				}
				else
				{
					arrayList6 = arrayList4;
				}
				IL_D8:
				arrayList6.Add(next);
				record = next;
				continue;
				IL_D5:
				arrayList6 = arrayList;
				goto IL_D8;
			}
			SharedFormulaRecord[] sharedFormulaRecords = new SharedFormulaRecord[arrayList2.Count];
			ArrayRecord[] arrayRecords = new ArrayRecord[arrayList3.Count];
			TableRecord[] tableRecords = new TableRecord[arrayList4.Count];
			sharedFormulaRecords = (SharedFormulaRecord[])arrayList2.ToArray(typeof(SharedFormulaRecord));
			CellReference[] firstCells = new CellReference[list.Count];
			firstCells = list.ToArray();
			arrayRecords = (ArrayRecord[])arrayList3.ToArray(typeof(ArrayRecord));
			tableRecords = (TableRecord[])arrayList4.ToArray(typeof(TableRecord));
			this._plainRecords = arrayList;
			this._sfm = SharedValueManager.Create(sharedFormulaRecords, firstCells, arrayRecords, tableRecords);
			this._mergedCellsRecords = new MergeCellsRecord[arrayList5.Count];
			this._mergedCellsRecords = (MergeCellsRecord[])arrayList5.ToArray(typeof(MergeCellsRecord));
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000CB2 RID: 3250 RVA: 0x0001F916 File Offset: 0x0001DB16
		public MergeCellsRecord[] LooseMergedCells
		{
			get
			{
				return this._mergedCellsRecords;
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x0001F91E File Offset: 0x0001DB1E
		public SharedValueManager SharedFormulaManager
		{
			get
			{
				return this._sfm;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000CB4 RID: 3252 RVA: 0x0001F926 File Offset: 0x0001DB26
		public RecordStream PlainRecordStream
		{
			get
			{
				return new RecordStream(this._plainRecords, 0);
			}
		}

		// Token: 0x040004B2 RID: 1202
		private ArrayList _plainRecords;

		// Token: 0x040004B3 RID: 1203
		private SharedValueManager _sfm;

		// Token: 0x040004B4 RID: 1204
		private MergeCellsRecord[] _mergedCellsRecords;
	}
}
