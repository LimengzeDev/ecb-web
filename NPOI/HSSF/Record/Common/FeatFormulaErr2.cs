using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Common
{
	// Token: 0x020000EF RID: 239
	public class FeatFormulaErr2 : SharedFeature
	{
		// Token: 0x060005F4 RID: 1524 RVA: 0x00015785 File Offset: 0x00013985
		public FeatFormulaErr2()
		{
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0001578D File Offset: 0x0001398D
		public FeatFormulaErr2(RecordInputStream in1)
		{
			this.errorCheck = in1.ReadInt();
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x000157A4 File Offset: 0x000139A4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" [FEATURE FORMULA ERRORS]\n");
			stringBuilder.Append("  checkCalculationErrors    = ");
			stringBuilder.Append("  checkEmptyCellRef         = ");
			stringBuilder.Append("  checkNumbersAsText        = ");
			stringBuilder.Append("  checkInconsistentRanges   = ");
			stringBuilder.Append("  checkInconsistentFormulas = ");
			stringBuilder.Append("  checkDateTimeFormats      = ");
			stringBuilder.Append("  checkUnprotectedFormulas  = ");
			stringBuilder.Append("  performDataValidation     = ");
			stringBuilder.Append(" [/FEATURE FORMULA ERRORS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x00015835 File Offset: 0x00013A35
		public void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteInt(this.errorCheck);
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x00015843 File Offset: 0x00013A43
		public int DataSize
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x00015846 File Offset: 0x00013A46
		public int RawErrorCheckValue
		{
			get
			{
				return this.errorCheck;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x0001584E File Offset: 0x00013A4E
		// (set) Token: 0x060005FB RID: 1531 RVA: 0x00015860 File Offset: 0x00013A60
		public bool CheckCalculationErrors
		{
			get
			{
				return FeatFormulaErr2.checkCalculationErrors.IsSet(this.errorCheck);
			}
			set
			{
				FeatFormulaErr2.checkCalculationErrors.SetBoolean(this.errorCheck, value);
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x00015874 File Offset: 0x00013A74
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x00015886 File Offset: 0x00013A86
		public bool CheckEmptyCellRef
		{
			get
			{
				return FeatFormulaErr2.checkEmptyCellRef.IsSet(this.errorCheck);
			}
			set
			{
				FeatFormulaErr2.checkEmptyCellRef.SetBoolean(this.errorCheck, value);
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x0001589A File Offset: 0x00013A9A
		// (set) Token: 0x060005FF RID: 1535 RVA: 0x000158AC File Offset: 0x00013AAC
		public bool CheckNumbersAsText
		{
			get
			{
				return FeatFormulaErr2.checkNumbersAsText.IsSet(this.errorCheck);
			}
			set
			{
				FeatFormulaErr2.checkNumbersAsText.SetBoolean(this.errorCheck, value);
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x000158C0 File Offset: 0x00013AC0
		// (set) Token: 0x06000601 RID: 1537 RVA: 0x000158D2 File Offset: 0x00013AD2
		public bool CheckInconsistentRanges
		{
			get
			{
				return FeatFormulaErr2.checkInconsistentRanges.IsSet(this.errorCheck);
			}
			set
			{
				FeatFormulaErr2.checkInconsistentRanges.SetBoolean(this.errorCheck, value);
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x000158E6 File Offset: 0x00013AE6
		// (set) Token: 0x06000603 RID: 1539 RVA: 0x000158F8 File Offset: 0x00013AF8
		public bool CheckInconsistentFormulas
		{
			get
			{
				return FeatFormulaErr2.checkInconsistentFormulas.IsSet(this.errorCheck);
			}
			set
			{
				FeatFormulaErr2.checkInconsistentFormulas.SetBoolean(this.errorCheck, value);
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x0001590C File Offset: 0x00013B0C
		// (set) Token: 0x06000605 RID: 1541 RVA: 0x0001591E File Offset: 0x00013B1E
		public bool CheckDateTimeFormats
		{
			get
			{
				return FeatFormulaErr2.checkDateTimeFormats.IsSet(this.errorCheck);
			}
			set
			{
				FeatFormulaErr2.checkDateTimeFormats.SetBoolean(this.errorCheck, value);
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x00015932 File Offset: 0x00013B32
		// (set) Token: 0x06000607 RID: 1543 RVA: 0x00015944 File Offset: 0x00013B44
		public bool CheckUnprotectedFormulas
		{
			get
			{
				return FeatFormulaErr2.checkUnprotectedFormulas.IsSet(this.errorCheck);
			}
			set
			{
				FeatFormulaErr2.checkUnprotectedFormulas.SetBoolean(this.errorCheck, value);
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x00015958 File Offset: 0x00013B58
		// (set) Token: 0x06000609 RID: 1545 RVA: 0x0001596A File Offset: 0x00013B6A
		public bool PerformDataValidation
		{
			get
			{
				return FeatFormulaErr2.performDataValidation.IsSet(this.errorCheck);
			}
			set
			{
				FeatFormulaErr2.performDataValidation.SetBoolean(this.errorCheck, value);
			}
		}

		// Token: 0x0400041B RID: 1051
		private static BitField checkCalculationErrors = BitFieldFactory.GetInstance(1);

		// Token: 0x0400041C RID: 1052
		private static BitField checkEmptyCellRef = BitFieldFactory.GetInstance(2);

		// Token: 0x0400041D RID: 1053
		private static BitField checkNumbersAsText = BitFieldFactory.GetInstance(4);

		// Token: 0x0400041E RID: 1054
		private static BitField checkInconsistentRanges = BitFieldFactory.GetInstance(8);

		// Token: 0x0400041F RID: 1055
		private static BitField checkInconsistentFormulas = BitFieldFactory.GetInstance(16);

		// Token: 0x04000420 RID: 1056
		private static BitField checkDateTimeFormats = BitFieldFactory.GetInstance(32);

		// Token: 0x04000421 RID: 1057
		private static BitField checkUnprotectedFormulas = BitFieldFactory.GetInstance(64);

		// Token: 0x04000422 RID: 1058
		private static BitField performDataValidation = BitFieldFactory.GetInstance(128);

		// Token: 0x04000423 RID: 1059
		private int errorCheck;
	}
}
