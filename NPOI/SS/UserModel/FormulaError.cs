using System;
using System.Collections.Generic;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200053C RID: 1340
	public class FormulaError
	{
		// Token: 0x06002D54 RID: 11604 RVA: 0x000909C8 File Offset: 0x0008EBC8
		static FormulaError()
		{
			FormulaError._values = new FormulaError[]
			{
				FormulaError.NULL,
				FormulaError.DIV0,
				FormulaError.VALUE,
				FormulaError.REF,
				FormulaError.NAME,
				FormulaError.NUM,
				FormulaError.NA,
				FormulaError.CIRCULAR_REF,
				FormulaError.FUNCTION_NOT_IMPLEMENTED
			};
			foreach (FormulaError formulaError in FormulaError._values)
			{
				FormulaError.bmap.Add(formulaError.Code, formulaError);
				FormulaError.imap.Add(formulaError.LongCode, formulaError);
				FormulaError.smap.Add(formulaError.String, formulaError);
			}
		}

		// Token: 0x06002D55 RID: 11605 RVA: 0x00090B2B File Offset: 0x0008ED2B
		private FormulaError(int type, string repr)
		{
			this.type = (byte)type;
			this.longType = type;
			this.repr = repr;
		}

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x06002D56 RID: 11606 RVA: 0x00090B49 File Offset: 0x0008ED49
		public byte Code
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x06002D57 RID: 11607 RVA: 0x00090B51 File Offset: 0x0008ED51
		public int LongCode
		{
			get
			{
				return this.longType;
			}
		}

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x06002D58 RID: 11608 RVA: 0x00090B59 File Offset: 0x0008ED59
		public string String
		{
			get
			{
				return this.repr;
			}
		}

		// Token: 0x06002D59 RID: 11609 RVA: 0x00090B64 File Offset: 0x0008ED64
		public static bool IsValidCode(int errorCode)
		{
			FormulaError[] values = FormulaError._values;
			int i = 0;
			while (i < values.Length)
			{
				FormulaError formulaError = values[i];
				bool result;
				if ((int)formulaError.Code == errorCode)
				{
					result = true;
				}
				else
				{
					if (formulaError.LongCode != errorCode)
					{
						i++;
						continue;
					}
					result = true;
				}
				return result;
			}
			return false;
		}

		// Token: 0x06002D5A RID: 11610 RVA: 0x00090BA6 File Offset: 0x0008EDA6
		public static FormulaError ForInt(byte type)
		{
			if (FormulaError.bmap.ContainsKey(type))
			{
				return FormulaError.bmap[type];
			}
			throw new ArgumentException("Unknown error type: " + type);
		}

		// Token: 0x06002D5B RID: 11611 RVA: 0x00090BD8 File Offset: 0x0008EDD8
		public static FormulaError ForInt(int type)
		{
			if (FormulaError.imap.ContainsKey(type))
			{
				return FormulaError.imap[type];
			}
			if (FormulaError.bmap.ContainsKey((byte)type))
			{
				return FormulaError.bmap[(byte)type];
			}
			throw new ArgumentException("Unknown error type: " + type);
		}

		// Token: 0x06002D5C RID: 11612 RVA: 0x00090C2E File Offset: 0x0008EE2E
		public static FormulaError ForString(string code)
		{
			if (FormulaError.smap.ContainsKey(code))
			{
				return FormulaError.smap[code];
			}
			throw new ArgumentException("Unknown error code: " + code);
		}

		// Token: 0x04001599 RID: 5529
		private static FormulaError[] _values;

		// Token: 0x0400159A RID: 5530
		public static readonly FormulaError NULL = new FormulaError(0, "#NULL!");

		// Token: 0x0400159B RID: 5531
		public static readonly FormulaError DIV0 = new FormulaError(7, "#DIV/0!");

		// Token: 0x0400159C RID: 5532
		public static readonly FormulaError VALUE = new FormulaError(15, "#VALUE!");

		// Token: 0x0400159D RID: 5533
		public static readonly FormulaError REF = new FormulaError(23, "#REF!");

		// Token: 0x0400159E RID: 5534
		public static readonly FormulaError NAME = new FormulaError(29, "#NAME?");

		// Token: 0x0400159F RID: 5535
		public static readonly FormulaError NUM = new FormulaError(36, "#NUM!");

		// Token: 0x040015A0 RID: 5536
		public static readonly FormulaError NA = new FormulaError(42, "#N/A");

		// Token: 0x040015A1 RID: 5537
		public static readonly FormulaError CIRCULAR_REF = new FormulaError(-60, "~CIRCULAR~REF~");

		// Token: 0x040015A2 RID: 5538
		public static readonly FormulaError FUNCTION_NOT_IMPLEMENTED = new FormulaError(-30, "~FUNCTION~NOT~IMPLEMENTED~");

		// Token: 0x040015A3 RID: 5539
		private byte type;

		// Token: 0x040015A4 RID: 5540
		private int longType;

		// Token: 0x040015A5 RID: 5541
		private string repr;

		// Token: 0x040015A6 RID: 5542
		private static Dictionary<string, FormulaError> smap = new Dictionary<string, FormulaError>();

		// Token: 0x040015A7 RID: 5543
		private static Dictionary<byte, FormulaError> bmap = new Dictionary<byte, FormulaError>();

		// Token: 0x040015A8 RID: 5544
		private static Dictionary<int, FormulaError> imap = new Dictionary<int, FormulaError>();
	}
}
