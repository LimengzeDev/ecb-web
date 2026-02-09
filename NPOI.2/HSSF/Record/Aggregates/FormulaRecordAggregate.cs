using System;
using NPOI.HSSF.Record.Formula;
using NPOI.SS.Util;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x0200014F RID: 335
	[Serializable]
	public class FormulaRecordAggregate : RecordAggregate, CellValueRecordInterface, IComparable, ICloneable
	{
		// Token: 0x06000C0C RID: 3084 RVA: 0x0001D808 File Offset: 0x0001BA08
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

		// Token: 0x06000C0D RID: 3085 RVA: 0x0001D889 File Offset: 0x0001BA89
		public override void Dispose()
		{
			this._formulaRecord = null;
			this._sharedValueManager.Dispose();
			this._stringRecord = null;
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x0001D8A4 File Offset: 0x0001BAA4
		public override int Serialize(int offset, byte[] data)
		{
			int num = offset + this._formulaRecord.Serialize(offset, data);
			if (this._stringRecord != null)
			{
				num += this._stringRecord.Serialize(num, data);
			}
			return num - offset;
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x0001D8E0 File Offset: 0x0001BAE0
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

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000C10 RID: 3088 RVA: 0x0001D934 File Offset: 0x0001BB34
		public override int RecordSize
		{
			get
			{
				return this._formulaRecord.RecordSize + ((this._stringRecord == null) ? 0 : this._stringRecord.RecordSize);
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000C11 RID: 3089 RVA: 0x0001D965 File Offset: 0x0001BB65
		public override short Sid
		{
			get
			{
				return -2000;
			}
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x0001D96C File Offset: 0x0001BB6C
		private static void HandleMissingSharedFormulaRecord(FormulaRecord formula)
		{
			Ptg ptg = formula.ParsedExpression[0];
			if (ptg is ExpPtg)
			{
				throw new RecordFormatException("SharedFormulaRecord not found for FormulaRecord with (isSharedFormula=true)");
			}
			formula.IsSharedFormula = false;
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000C13 RID: 3091 RVA: 0x0001D99C File Offset: 0x0001BB9C
		// (set) Token: 0x06000C14 RID: 3092 RVA: 0x0001D9A4 File Offset: 0x0001BBA4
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

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000C15 RID: 3093 RVA: 0x0001D9AD File Offset: 0x0001BBAD
		// (set) Token: 0x06000C16 RID: 3094 RVA: 0x0001D9B5 File Offset: 0x0001BBB5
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

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000C17 RID: 3095 RVA: 0x0001D9BE File Offset: 0x0001BBBE
		// (set) Token: 0x06000C18 RID: 3096 RVA: 0x0001D9CB File Offset: 0x0001BBCB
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

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000C19 RID: 3097 RVA: 0x0001D9D9 File Offset: 0x0001BBD9
		// (set) Token: 0x06000C1A RID: 3098 RVA: 0x0001D9E6 File Offset: 0x0001BBE6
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

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000C1B RID: 3099 RVA: 0x0001D9F4 File Offset: 0x0001BBF4
		// (set) Token: 0x06000C1C RID: 3100 RVA: 0x0001DA01 File Offset: 0x0001BC01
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

		// Token: 0x06000C1D RID: 3101 RVA: 0x0001DA0F File Offset: 0x0001BC0F
		public int CompareTo(object o)
		{
			return this._formulaRecord.CompareTo(o);
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x0001DA1D File Offset: 0x0001BC1D
		public override bool Equals(object obj)
		{
			return this._formulaRecord.Equals(obj);
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x0001DA2B File Offset: 0x0001BC2B
		public override string ToString()
		{
			return this._formulaRecord.ToString();
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000C20 RID: 3104 RVA: 0x0001DA38 File Offset: 0x0001BC38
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

		// Token: 0x06000C21 RID: 3105 RVA: 0x0001DA4F File Offset: 0x0001BC4F
		public void SetCachedDoubleResult(double value)
		{
			this._stringRecord = null;
			this._formulaRecord.Value = value;
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x0001DA64 File Offset: 0x0001BC64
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

		// Token: 0x06000C23 RID: 3107 RVA: 0x0001DAB0 File Offset: 0x0001BCB0
		public void SetCachedBooleanResult(bool value)
		{
			this._stringRecord = null;
			this._formulaRecord.SetCachedResultBoolean(value);
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x0001DAC5 File Offset: 0x0001BCC5
		public void SetCachedErrorResult(int errorCode)
		{
			this._stringRecord = null;
			this._formulaRecord.SetCachedResultErrorCode(errorCode);
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x0001DADA File Offset: 0x0001BCDA
		public object Clone()
		{
			return this;
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000C26 RID: 3110 RVA: 0x0001DADD File Offset: 0x0001BCDD
		public Ptg[] FormulaTokens
		{
			get
			{
				if (this._sharedFormulaRecord == null)
				{
					return this._formulaRecord.ParsedExpression;
				}
				return this._sharedFormulaRecord.GetFormulaTokens(this._formulaRecord);
			}
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x0001DB04 File Offset: 0x0001BD04
		public void NotifyFormulaChanging()
		{
			if (this._sharedFormulaRecord != null)
			{
				this._sharedValueManager.Unlink(this._sharedFormulaRecord);
			}
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x0001DB1F File Offset: 0x0001BD1F
		public void SetParsedExpression(Ptg[] ptgs)
		{
			this.NotifyFormulaChanging();
			this._formulaRecord.ParsedExpression = ptgs;
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x0001DB34 File Offset: 0x0001BD34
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

		// Token: 0x0400048A RID: 1162
		public const short sid = -2000;

		// Token: 0x0400048B RID: 1163
		private FormulaRecord _formulaRecord;

		// Token: 0x0400048C RID: 1164
		private SharedValueManager _sharedValueManager;

		// Token: 0x0400048D RID: 1165
		private StringRecord _stringRecord;

		// Token: 0x0400048E RID: 1166
		private SharedFormulaRecord _sharedFormulaRecord;
	}
}
