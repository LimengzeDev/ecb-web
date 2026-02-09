using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.Formula;
using NPOI.SS.Util;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x020000A5 RID: 165
	public class CFRecordsAggregate : RecordAggregate
	{
		// Token: 0x06000510 RID: 1296 RVA: 0x0000CAFC File Offset: 0x0000ACFC
		private CFRecordsAggregate(CFHeaderRecord pHeader, CFRuleRecord[] pRules)
		{
			if (pHeader == null)
			{
				throw new ArgumentException("header must not be null");
			}
			if (pRules == null)
			{
				throw new ArgumentException("rules must not be null");
			}
			if (pRules.Length > 3)
			{
				throw new ArgumentException("No more than " + 3 + " rules may be specified");
			}
			this.header = pHeader;
			this.rules = new List<CFRuleRecord>(3);
			for (int i = 0; i < pRules.Length; i++)
			{
				this.rules.Add(pRules[i]);
			}
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0000CB7B File Offset: 0x0000AD7B
		public override void Dispose()
		{
			this.header = null;
			this.rules = null;
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0000CB8B File Offset: 0x0000AD8B
		public CFRecordsAggregate(CellRangeAddress[] regions, CFRuleRecord[] rules) : this(new CFHeaderRecord(regions, rules.Length), rules)
		{
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0000CBA0 File Offset: 0x0000ADA0
		public static CFRecordsAggregate CreateCFAggregate(RecordStream rs)
		{
			Record next = rs.GetNext();
			if (next.Sid != 432)
			{
				throw new InvalidOperationException(string.Concat(new object[]
				{
					"next record sid was ",
					next.Sid,
					" instead of ",
					432,
					" as expected"
				}));
			}
			CFHeaderRecord cfheaderRecord = (CFHeaderRecord)next;
			int numberOfConditionalFormats = cfheaderRecord.NumberOfConditionalFormats;
			CFRuleRecord[] array = new CFRuleRecord[numberOfConditionalFormats];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (CFRuleRecord)rs.GetNext();
			}
			return new CFRecordsAggregate(cfheaderRecord, array);
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0000CC4C File Offset: 0x0000AE4C
		public static CFRecordsAggregate CreateCFAggregate(IList recs, int pOffset)
		{
			Record record = (Record)recs[pOffset];
			if (record.Sid != 432)
			{
				throw new InvalidOperationException(string.Concat(new object[]
				{
					"next record sid was ",
					record.Sid,
					" instead of ",
					432,
					" as expected"
				}));
			}
			CFHeaderRecord cfheaderRecord = (CFHeaderRecord)record;
			int numberOfConditionalFormats = cfheaderRecord.NumberOfConditionalFormats;
			CFRuleRecord[] array = new CFRuleRecord[numberOfConditionalFormats];
			int num = pOffset;
			int i;
			for (i = 0; i < array.Length; i++)
			{
				num++;
				if (num >= recs.Count)
				{
					break;
				}
				record = (Record)recs[num];
				if (!(record is CFRuleRecord))
				{
					break;
				}
				array[i] = (CFRuleRecord)record;
			}
			if (i < numberOfConditionalFormats)
			{
				cfheaderRecord.NumberOfConditionalFormats = numberOfConditionalFormats;
				CFRuleRecord[] array2 = new CFRuleRecord[i];
				Array.Copy(array, 0, array2, 0, i);
				array = array2;
			}
			return new CFRecordsAggregate(cfheaderRecord, array);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0000CD48 File Offset: 0x0000AF48
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			rv.VisitRecord(this.header);
			for (int i = 0; i < this.rules.Count; i++)
			{
				CFRuleRecord r = this.rules[i];
				rv.VisitRecord(r);
			}
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0000CD8C File Offset: 0x0000AF8C
		public CFRecordsAggregate CloneCFAggregate()
		{
			CFRuleRecord[] array = new CFRuleRecord[this.rules.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (CFRuleRecord)this.GetRule(i).Clone();
			}
			return new CFRecordsAggregate((CFHeaderRecord)this.header.Clone(), array);
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x0000CDE2 File Offset: 0x0000AFE2
		public override short Sid
		{
			get
			{
				return -2008;
			}
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x0000CDEC File Offset: 0x0000AFEC
		public override int Serialize(int offset, byte[] data)
		{
			int count = this.rules.Count;
			this.header.NumberOfConditionalFormats = count;
			int num = offset + this.header.Serialize(offset, data);
			for (int i = 0; i < count; i++)
			{
				num += this.GetRule(i).Serialize(num, data);
			}
			return num - offset;
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x0000CE43 File Offset: 0x0000B043
		public CFHeaderRecord Header
		{
			get
			{
				return this.header;
			}
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0000CE4C File Offset: 0x0000B04C
		private void CheckRuleIndex(int idx)
		{
			if (idx < 0 || idx >= this.rules.Count)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Bad rule record index (",
					idx,
					") nRules=",
					this.rules.Count
				}));
			}
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0000CEAA File Offset: 0x0000B0AA
		public CFRuleRecord GetRule(int idx)
		{
			this.CheckRuleIndex(idx);
			return this.rules[idx];
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0000CEBF File Offset: 0x0000B0BF
		public void SetRule(int idx, CFRuleRecord r)
		{
			this.CheckRuleIndex(idx);
			this.rules[idx] = r;
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0000CED8 File Offset: 0x0000B0D8
		public bool UpdateFormulasAfterCellShift(FormulaShifter shifter, int currentExternSheetIx)
		{
			CellRangeAddress[] cellRanges = this.header.CellRanges;
			bool flag = false;
			ArrayList arrayList = new ArrayList();
			foreach (CellRangeAddress cellRangeAddress in cellRanges)
			{
				CellRangeAddress cellRangeAddress2 = CFRecordsAggregate.ShiftRange(shifter, cellRangeAddress, currentExternSheetIx);
				if (cellRangeAddress2 == null)
				{
					flag = true;
				}
				else
				{
					arrayList.Add(cellRangeAddress2);
					if (cellRangeAddress2 != cellRangeAddress)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				int count = arrayList.Count;
				if (count == 0)
				{
					return false;
				}
				CellRangeAddress[] cellRanges2 = new CellRangeAddress[count];
				cellRanges2 = (CellRangeAddress[])arrayList.ToArray(typeof(CellRangeAddress));
				this.header.CellRanges = cellRanges2;
			}
			for (int j = 0; j < this.rules.Count; j++)
			{
				CFRuleRecord cfruleRecord = this.rules[j];
				Ptg[] array = cfruleRecord.ParsedExpression1;
				if (array != null && shifter.AdjustFormula(array, currentExternSheetIx))
				{
					cfruleRecord.ParsedExpression1 = array;
				}
				array = cfruleRecord.ParsedExpression2;
				if (array != null && shifter.AdjustFormula(array, currentExternSheetIx))
				{
					cfruleRecord.ParsedExpression2 = array;
				}
			}
			return true;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0000CFDC File Offset: 0x0000B1DC
		private static CellRangeAddress ShiftRange(FormulaShifter shifter, CellRangeAddress cra, int currentExternSheetIx)
		{
			AreaPtg areaPtg = new AreaPtg(cra.FirstRow, cra.LastRow, cra.FirstColumn, cra.LastColumn, false, false, false, false);
			Ptg[] array = new Ptg[]
			{
				areaPtg
			};
			if (!shifter.AdjustFormula(array, currentExternSheetIx))
			{
				return cra;
			}
			Ptg ptg = array[0];
			if (ptg is AreaPtg)
			{
				AreaPtg areaPtg2 = (AreaPtg)ptg;
				return new CellRangeAddress(areaPtg2.FirstRow, areaPtg2.LastRow, areaPtg2.FirstColumn, areaPtg2.LastColumn);
			}
			if (ptg is AreaErrPtg)
			{
				return null;
			}
			throw new InvalidCastException("Unexpected shifted ptg class (" + ptg.GetType().Name + ")");
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0000D084 File Offset: 0x0000B284
		public void AddRule(CFRuleRecord r)
		{
			if (this.rules.Count >= 3)
			{
				throw new InvalidOperationException("Cannot have more than " + 3 + " conditional format rules");
			}
			this.rules.Add(r);
			this.header.NumberOfConditionalFormats = this.rules.Count;
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x0000D0DC File Offset: 0x0000B2DC
		public int NumberOfRules
		{
			get
			{
				return this.rules.Count;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x0000D0EC File Offset: 0x0000B2EC
		public override int RecordSize
		{
			get
			{
				int num = 0;
				if (this.header != null)
				{
					num += this.header.RecordSize;
				}
				if (this.rules != null)
				{
					foreach (object obj in this.rules)
					{
						num += ((Record)obj).RecordSize;
					}
				}
				return num;
			}
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0000D148 File Offset: 0x0000B348
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CF]\n");
			if (this.header != null)
			{
				stringBuilder.Append(this.header.ToString());
			}
			for (int i = 0; i < this.rules.Count; i++)
			{
				CFRuleRecord cfruleRecord = this.rules[i];
				if (cfruleRecord != null)
				{
					stringBuilder.Append(cfruleRecord.ToString());
				}
			}
			stringBuilder.Append("[/CF]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04000256 RID: 598
		private const int MAX_CONDTIONAL_FORMAT_RULES = 3;

		// Token: 0x04000257 RID: 599
		public const short sid = -2008;

		// Token: 0x04000258 RID: 600
		private CFHeaderRecord header;

		// Token: 0x04000259 RID: 601
		private List<CFRuleRecord> rules;
	}
}
