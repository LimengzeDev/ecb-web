using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using NPOI.HSSF.Model;
using NPOI.SS.Formula;
using NPOI.SS.Formula.PTG;
using NPOI.SS.Util;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x0200019B RID: 411
	public class CFRecordsAggregate : RecordAggregate
	{
		// Token: 0x06000D5A RID: 3418 RVA: 0x00034514 File Offset: 0x00032714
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
				Console.WriteLine(string.Concat(new object[]
				{
					"Excel versions before 2007 require that No more than ",
					3,
					" rules may be specified, ",
					pRules.Length,
					" were found, this file will cause problems with old Excel versions"
				}));
			}
			this.header = pHeader;
			this.rules = new List<CFRuleRecord>(3);
			for (int i = 0; i < pRules.Length; i++)
			{
				this.rules.Add(pRules[i]);
			}
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x000345B6 File Offset: 0x000327B6
		public CFRecordsAggregate(CellRangeAddress[] regions, CFRuleRecord[] rules) : this(new CFHeaderRecord(regions, rules.Length), rules)
		{
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x000345C8 File Offset: 0x000327C8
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

		// Token: 0x06000D5D RID: 3421 RVA: 0x00034674 File Offset: 0x00032874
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

		// Token: 0x06000D5E RID: 3422 RVA: 0x00034770 File Offset: 0x00032970
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			rv.VisitRecord(this.header);
			for (int i = 0; i < this.rules.Count; i++)
			{
				CFRuleRecord r = this.rules[i];
				rv.VisitRecord(r);
			}
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x000347B4 File Offset: 0x000329B4
		public CFRecordsAggregate CloneCFAggregate()
		{
			CFRuleRecord[] array = new CFRuleRecord[this.rules.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (CFRuleRecord)this.GetRule(i).Clone();
			}
			return new CFRecordsAggregate((CFHeaderRecord)this.header.Clone(), array);
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000D60 RID: 3424 RVA: 0x0003480A File Offset: 0x00032A0A
		public override short Sid
		{
			get
			{
				return -2008;
			}
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x00034814 File Offset: 0x00032A14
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

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000D62 RID: 3426 RVA: 0x0003486B File Offset: 0x00032A6B
		public CFHeaderRecord Header
		{
			get
			{
				return this.header;
			}
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x00034874 File Offset: 0x00032A74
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

		// Token: 0x06000D64 RID: 3428 RVA: 0x000348D2 File Offset: 0x00032AD2
		public CFRuleRecord GetRule(int idx)
		{
			this.CheckRuleIndex(idx);
			return this.rules[idx];
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x000348E7 File Offset: 0x00032AE7
		public void SetRule(int idx, CFRuleRecord r)
		{
			this.CheckRuleIndex(idx);
			this.rules[idx] = r;
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x00034900 File Offset: 0x00032B00
		public bool UpdateFormulasAfterCellShift(FormulaShifter shifter, int currentExternSheetIx)
		{
			CellRangeAddress[] cellRanges = this.header.CellRanges;
			bool flag = false;
			List<CellRangeAddress> list = new List<CellRangeAddress>();
			foreach (CellRangeAddress cellRangeAddress in cellRanges)
			{
				CellRangeAddress cellRangeAddress2 = CFRecordsAggregate.ShiftRange(shifter, cellRangeAddress, currentExternSheetIx);
				if (cellRangeAddress2 == null)
				{
					flag = true;
				}
				else
				{
					list.Add(cellRangeAddress2);
					if (cellRangeAddress2 != cellRangeAddress)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				int count = list.Count;
				if (count == 0)
				{
					return false;
				}
				CellRangeAddress[] cellRanges2 = new CellRangeAddress[count];
				cellRanges2 = list.ToArray();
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

		// Token: 0x06000D67 RID: 3431 RVA: 0x000349F4 File Offset: 0x00032BF4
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

		// Token: 0x06000D68 RID: 3432 RVA: 0x00034A9C File Offset: 0x00032C9C
		public void AddRule(CFRuleRecord r)
		{
			if (this.rules.Count >= 3)
			{
				Console.WriteLine("Excel versions before 2007 cannot cope with any more than " + 3 + " - this file will cause problems with old Excel versions");
			}
			this.rules.Add(r);
			this.header.NumberOfConditionalFormats = this.rules.Count;
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000D69 RID: 3433 RVA: 0x00034AF3 File Offset: 0x00032CF3
		public int NumberOfRules
		{
			get
			{
				return this.rules.Count;
			}
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x00034B00 File Offset: 0x00032D00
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

		// Token: 0x0400081F RID: 2079
		private const int MAX_97_2003_CONDTIONAL_FORMAT_RULES = 3;

		// Token: 0x04000820 RID: 2080
		public const short sid = -2008;

		// Token: 0x04000821 RID: 2081
		private CFHeaderRecord header;

		// Token: 0x04000822 RID: 2082
		private List<CFRuleRecord> rules;
	}
}
