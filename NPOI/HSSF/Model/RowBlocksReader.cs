using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;
using NPOI.SS.Util;

namespace NPOI.HSSF.Model
{
	// Token: 0x02000190 RID: 400
	public class RowBlocksReader
	{
		// Token: 0x06000C13 RID: 3091 RVA: 0x0002EED4 File Offset: 0x0002D0D4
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
			List<ArrayRecord> arrayRecords = new List<ArrayRecord>(arrayList3.Count);
			List<TableRecord> tableRecords = new List<TableRecord>(arrayList4.Count);
			sharedFormulaRecords = (SharedFormulaRecord[])arrayList2.ToArray(typeof(SharedFormulaRecord));
			CellReference[] firstCells = new CellReference[list.Count];
			firstCells = list.ToArray();
			arrayRecords = new List<ArrayRecord>((ArrayRecord[])arrayList3.ToArray(typeof(ArrayRecord)));
			tableRecords = new List<TableRecord>((TableRecord[])arrayList4.ToArray(typeof(TableRecord)));
			this._plainRecords = arrayList;
			this._sfm = SharedValueManager.Create(sharedFormulaRecords, firstCells, arrayRecords, tableRecords);
			this._mergedCellsRecords = new MergeCellsRecord[arrayList5.Count];
			this._mergedCellsRecords = (MergeCellsRecord[])arrayList5.ToArray(typeof(MergeCellsRecord));
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000C14 RID: 3092 RVA: 0x0002F0AC File Offset: 0x0002D2AC
		public MergeCellsRecord[] LooseMergedCells
		{
			get
			{
				return this._mergedCellsRecords;
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000C15 RID: 3093 RVA: 0x0002F0B4 File Offset: 0x0002D2B4
		public SharedValueManager SharedFormulaManager
		{
			get
			{
				return this._sfm;
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000C16 RID: 3094 RVA: 0x0002F0BC File Offset: 0x0002D2BC
		public RecordStream PlainRecordStream
		{
			get
			{
				return new RecordStream(this._plainRecords, 0);
			}
		}

		// Token: 0x040007D8 RID: 2008
		private ArrayList _plainRecords;

		// Token: 0x040007D9 RID: 2009
		private SharedValueManager _sfm;

		// Token: 0x040007DA RID: 2010
		private MergeCellsRecord[] _mergedCellsRecords;
	}
}
