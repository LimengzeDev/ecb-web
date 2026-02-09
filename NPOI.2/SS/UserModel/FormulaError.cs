using System;
using System.Collections.Generic;

namespace NPOI.SS.UserModel
{
	// Token: 0x020000B0 RID: 176
	public class FormulaError
	{
		// Token: 0x060005A2 RID: 1442 RVA: 0x0000D454 File Offset: 0x0000B654
		private FormulaError(int type, string repr)
		{
			this.type = (byte)type;
			this.repr = repr;
			FormulaError.imap.Add(this.Code, this);
			FormulaError.smap.Add(this.String, this);
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x0000D48D File Offset: 0x0000B68D
		public byte Code
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x0000D495 File Offset: 0x0000B695
		public string String
		{
			get
			{
				return this.repr;
			}
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x0000D4A0 File Offset: 0x0000B6A0
		public static FormulaError ForInt(byte type)
		{
			FormulaError formulaError = FormulaError.imap[type];
			if (formulaError == null)
			{
				throw new ArgumentException("Unknown error type: " + type);
			}
			return formulaError;
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x0000D4D4 File Offset: 0x0000B6D4
		public static FormulaError ForString(string code)
		{
			FormulaError formulaError = FormulaError.smap[code];
			if (formulaError == null)
			{
				throw new ArgumentException("Unknown error code: " + code);
			}
			return formulaError;
		}

		// Token: 0x0400027E RID: 638
		public static FormulaError NULL = new FormulaError(0, "#NULL!");

		// Token: 0x0400027F RID: 639
		public static FormulaError DIV0 = new FormulaError(7, "#DIV/0!");

		// Token: 0x04000280 RID: 640
		public static FormulaError VALUE = new FormulaError(15, "#VALUE!");

		// Token: 0x04000281 RID: 641
		public static FormulaError REF = new FormulaError(29, "#REF!");

		// Token: 0x04000282 RID: 642
		public static FormulaError NAME = new FormulaError(29, "#NAME?");

		// Token: 0x04000283 RID: 643
		public static FormulaError NUM = new FormulaError(36, "#NUM!");

		// Token: 0x04000284 RID: 644
		public static FormulaError NA = new FormulaError(42, "#N/A");

		// Token: 0x04000285 RID: 645
		private byte type;

		// Token: 0x04000286 RID: 646
		private string repr;

		// Token: 0x04000287 RID: 647
		private static Dictionary<string, FormulaError> smap = new Dictionary<string, FormulaError>();

		// Token: 0x04000288 RID: 648
		private static Dictionary<byte, FormulaError> imap = new Dictionary<byte, FormulaError>();
	}
}
