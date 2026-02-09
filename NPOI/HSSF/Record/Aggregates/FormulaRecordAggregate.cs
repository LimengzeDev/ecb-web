using System;
using NPOI.SS.Formula;
using NPOI.SS.Formula.PTG;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x020001A2 RID: 418
	[Serializable]
	public class FormulaRecordAggregate : RecordAggregate, CellValueRecordInterface, IComparable, ICloneable
	{
		// Token: 0x06000DA5 RID: 3493 RVA: 0x00035BA0 File Offset: 0x00033DA0
		public FormulaRecordAggregate(FormulaRecord formulaRec, StringRecord stringRec, SharedValueManager svm)
		{
			if (svm == null)
			{
				throw new ArgumentException("sfm must not be null");
			}
			if (formulaRec.HasCachedResultString)
			{
				if (stringRec == null)
				{
					throw new RecordFormatException("Formula record flag is set but String record was not found");
				}
				this._stringRecord = stringRec;
			}
			else
			{
				this._stringRecord = null;
			}
			this._formulaRecord = formulaRec;
			this._sharedValueManager = svm;
			if (formulaRec.IsSharedFormula)
			{
				CellReference expReference = formulaRec.Formula.ExpReference;
				if (expReference == null)
				{
					FormulaRecordAggregate.HandleMissingSharedFormulaRecord(formulaRec);
					return;
				}
				this._sharedFormulaRecord = svm.LinkSharedFormulaRecord(expReference, this);
			}
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x00035C21 File Offset: 0x00033E21
		public void NotifyFormulaChanging()
		{
			if (this._sharedFormulaRecord != null)
			{
				this._sharedValueManager.Unlink(this._sharedFormulaRecord);
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000DA7 RID: 3495 RVA: 0x00035C3C File Offset: 0x00033E3C
		public bool IsPartOfArrayFormula
		{
			get
			{
				if (this._sharedFormulaRecord != null)
				{
					return false;
				}
				CellReference expReference = this._formulaRecord.Formula.ExpReference;
				ArrayRecord arrayRecord = (expReference == null) ? null : this._sharedValueManager.GetArrayRecord(expReference.Row, (int)expReference.Col);
				return arrayRecord != null;
			}
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x00035C8C File Offset: 0x00033E8C
		public override int Serialize(int offset, byte[] data)
		{
			int num = offset + this._formulaRecord.Serialize(offset, data);
			if (this._stringRecord != null)
			{
				num += this._stringRecord.Serialize(num, data);
			}
			return num - offset;
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x00035CC8 File Offset: 0x00033EC8
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			rv.VisitRecord(this._formulaRecord);
			Record recordForFirstCell = this._sharedValueManager.GetRecordForFirstCell(this);
			if (recordForFirstCell != null)
			{
				rv.VisitRecord(recordForFirstCell);
			}
			if (this._formulaRecord.HasCachedResultString && this._stringRecord != null)
			{
				rv.VisitRecord(this._stringRecord);
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x00035D1C File Offset: 0x00033F1C
		public override int RecordSize
		{
			get
			{
				return this._formulaRecord.RecordSize + ((this._stringRecord == null) ? 0 : this._stringRecord.RecordSize);
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000DAB RID: 3499 RVA: 0x00035D4D File Offset: 0x00033F4D
		public override short Sid
		{
			get
			{
				return -2000;
			}
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x00035D54 File Offset: 0x00033F54
		private static void HandleMissingSharedFormulaRecord(FormulaRecord formula)
		{
			Ptg ptg = formula.ParsedExpression[0];
			if (ptg is ExpPtg)
			{
				throw new RecordFormatException("SharedFormulaRecord not found for FormulaRecord with (isSharedFormula=true)");
			}
			formula.IsSharedFormula = false;
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000DAD RID: 3501 RVA: 0x00035D84 File Offset: 0x00033F84
		// (set) Token: 0x06000DAE RID: 3502 RVA: 0x00035D8C File Offset: 0x00033F8C
		public FormulaRecord FormulaRecord
		{
			get
			{
				return this._formulaRecord;
			}
			set
			{
				this._formulaRecord = value;
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000DAF RID: 3503 RVA: 0x00035D95 File Offset: 0x00033F95
		// (set) Token: 0x06000DB0 RID: 3504 RVA: 0x00035D9D File Offset: 0x00033F9D
		public StringRecord StringRecord
		{
			get
			{
				return this._stringRecord;
			}
			set
			{
				this._stringRecord = value;
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000DB1 RID: 3505 RVA: 0x00035DA6 File Offset: 0x00033FA6
		// (set) Token: 0x06000DB2 RID: 3506 RVA: 0x00035DB3 File Offset: 0x00033FB3
		public short XFIndex
		{
			get
			{
				return this._formulaRecord.XFIndex;
			}
			set
			{
				this._formulaRecord.XFIndex = value;
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000DB3 RID: 3507 RVA: 0x00035DC1 File Offset: 0x00033FC1
		// (set) Token: 0x06000DB4 RID: 3508 RVA: 0x00035DCE File Offset: 0x00033FCE
		public int Column
		{
			get
			{
				return this._formulaRecord.Column;
			}
			set
			{
				this._formulaRecord.Column = value;
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000DB5 RID: 3509 RVA: 0x00035DDC File Offset: 0x00033FDC
		// (set) Token: 0x06000DB6 RID: 3510 RVA: 0x00035DE9 File Offset: 0x00033FE9
		public int Row
		{
			get
			{
				return this._formulaRecord.Row;
			}
			set
			{
				this._formulaRecord.Row = value;
			}
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x00035DF7 File Offset: 0x00033FF7
		public int CompareTo(object o)
		{
			return this._formulaRecord.CompareTo(o);
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x00035E05 File Offset: 0x00034005
		public override bool Equals(object obj)
		{
			return this._formulaRecord.Equals(obj);
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x00035E13 File Offset: 0x00034013
		public override int GetHashCode()
		{
			return this._formulaRecord.GetHashCode();
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x00035E20 File Offset: 0x00034020
		public override string ToString()
		{
			return this._formulaRecord.ToString();
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000DBB RID: 3515 RVA: 0x00035E2D File Offset: 0x0003402D
		public string StringValue
		{
			get
			{
				if (this._stringRecord == null)
				{
					return null;
				}
				return this._stringRecord.String;
			}
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x00035E44 File Offset: 0x00034044
		public void SetCachedDoubleResult(double value)
		{
			this._stringRecord = null;
			this._formulaRecord.Value = value;
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x00035E5C File Offset: 0x0003405C
		public void SetCachedStringResult(string value)
		{
			if (this._stringRecord == null)
			{
				this._stringRecord = new StringRecord();
			}
			this._stringRecord.String = value;
			if (value.Length < 1)
			{
				this._formulaRecord.SetCachedResultTypeEmptyString();
				return;
			}
			this._formulaRecord.SetCachedResultTypeString();
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x00035EA8 File Offset: 0x000340A8
		public void SetCachedBooleanResult(bool value)
		{
			this._stringRecord = null;
			this._formulaRecord.SetCachedResultBoolean(value);
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x00035EBD File Offset: 0x000340BD
		public void SetCachedErrorResult(int errorCode)
		{
			this._stringRecord = null;
			this._formulaRecord.SetCachedResultErrorCode(errorCode);
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x00035ED2 File Offset: 0x000340D2
		public object Clone()
		{
			return this;
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000DC1 RID: 3521 RVA: 0x00035ED8 File Offset: 0x000340D8
		public Ptg[] FormulaTokens
		{
			get
			{
				if (this._sharedFormulaRecord != null)
				{
					return this._sharedFormulaRecord.GetFormulaTokens(this._formulaRecord);
				}
				CellReference expReference = this._formulaRecord.Formula.ExpReference;
				if (expReference != null)
				{
					ArrayRecord arrayRecord = this._sharedValueManager.GetArrayRecord(expReference.Row, (int)expReference.Col);
					return arrayRecord.FormulaTokens;
				}
				return this._formulaRecord.ParsedExpression;
			}
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x00035F3D File Offset: 0x0003413D
		public void SetParsedExpression(Ptg[] ptgs)
		{
			this.NotifyFormulaChanging();
			this._formulaRecord.ParsedExpression = ptgs;
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x00035F54 File Offset: 0x00034154
		public void UnlinkSharedFormula()
		{
			SharedFormulaRecord sharedFormulaRecord = this._sharedFormulaRecord;
			if (sharedFormulaRecord == null)
			{
				throw new InvalidOperationException("Formula not linked to shared formula");
			}
			Ptg[] formulaTokens = sharedFormulaRecord.GetFormulaTokens(this._formulaRecord);
			this._formulaRecord.SetParsedExpression(formulaTokens);
			this._formulaRecord.SetSharedFormula(false);
			this._sharedFormulaRecord = null;
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x00035FA4 File Offset: 0x000341A4
		public CellRangeAddress GetArrayFormulaRange()
		{
			if (this._sharedFormulaRecord != null)
			{
				throw new InvalidOperationException("not an array formula cell.");
			}
			CellReference expReference = this._formulaRecord.Formula.ExpReference;
			if (expReference == null)
			{
				throw new InvalidOperationException("not an array formula cell.");
			}
			ArrayRecord arrayRecord = this._sharedValueManager.GetArrayRecord(expReference.Row, (int)expReference.Col);
			if (arrayRecord == null)
			{
				throw new InvalidOperationException("ArrayRecord was not found for the locator " + expReference.FormatAsString());
			}
			CellRangeAddress8Bit range = arrayRecord.Range;
			return new CellRangeAddress(range.FirstRow, range.LastRow, range.FirstColumn, range.LastColumn);
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x00036038 File Offset: 0x00034238
		public void SetArrayFormula(CellRangeAddress r, Ptg[] ptgs)
		{
			ArrayRecord ar = new ArrayRecord(Formula.Create(ptgs), new CellRangeAddress8Bit(r.FirstRow, r.LastRow, r.FirstColumn, r.LastColumn));
			this._sharedValueManager.AddArrayRecord(ar);
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x0003607C File Offset: 0x0003427C
		public CellRangeAddress RemoveArrayFormula(int rowIndex, int columnIndex)
		{
			CellRangeAddress8Bit cellRangeAddress8Bit = this._sharedValueManager.RemoveArrayFormula(rowIndex, columnIndex);
			this._formulaRecord.ParsedExpression = null;
			return new CellRangeAddress(cellRangeAddress8Bit.FirstRow, cellRangeAddress8Bit.LastRow, cellRangeAddress8Bit.FirstColumn, cellRangeAddress8Bit.LastColumn);
		}

		// Token: 0x0400082C RID: 2092
		public const short sid = -2000;

		// Token: 0x0400082D RID: 2093
		private FormulaRecord _formulaRecord;

		// Token: 0x0400082E RID: 2094
		private SharedValueManager _sharedValueManager;

		// Token: 0x0400082F RID: 2095
		private StringRecord _stringRecord;

		// Token: 0x04000830 RID: 2096
		[NonSerialized]
		private SharedFormulaRecord _sharedFormulaRecord;
	}
}
