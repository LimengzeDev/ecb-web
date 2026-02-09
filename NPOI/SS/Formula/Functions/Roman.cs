using System;
using System.Text;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000C0 RID: 192
	public class Roman : Fixed2ArgFunction
	{
		// Token: 0x06000431 RID: 1073 RVA: 0x000108A4 File Offset: 0x0000EAA4
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval numberVE, ValueEval formVE)
		{
			int num = 0;
			try
			{
				ValueEval singleValue = OperandResolver.GetSingleValue(numberVE, srcRowIndex, srcColumnIndex);
				num = OperandResolver.CoerceValueToInt(singleValue);
			}
			catch (EvaluationException)
			{
				return ErrorEval.VALUE_INVALID;
			}
			if (num < 0)
			{
				return ErrorEval.VALUE_INVALID;
			}
			if (num > 3999)
			{
				return ErrorEval.VALUE_INVALID;
			}
			if (num == 0)
			{
				return new StringEval("");
			}
			int num2 = 0;
			try
			{
				ValueEval singleValue2 = OperandResolver.GetSingleValue(formVE, srcRowIndex, srcColumnIndex);
				num2 = OperandResolver.CoerceValueToInt(singleValue2);
			}
			catch (EvaluationException)
			{
				return ErrorEval.NUM_ERROR;
			}
			if (num2 > 4 || num2 < 0)
			{
				return ErrorEval.VALUE_INVALID;
			}
			string text = this.integerToRoman(num);
			if (num2 == 0)
			{
				return new StringEval(text);
			}
			return new StringEval(this.MakeConcise(text, num2));
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00010964 File Offset: 0x0000EB64
		private string integerToRoman(int number)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < 13; i++)
			{
				while (number >= Roman.VALUES[i])
				{
					number -= Roman.VALUES[i];
					stringBuilder.Append(Roman.ROMAN[i]);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x000109B0 File Offset: 0x0000EBB0
		public string MakeConcise(string result, int form)
		{
			if (form > 0)
			{
				result = result.Replace("XLV", "VL");
				result = result.Replace("XCV", "VC");
				result = result.Replace("CDL", "LD");
				result = result.Replace("CML", "LM");
				result = result.Replace("CMVC", "LMVL");
			}
			if (form == 1)
			{
				result = result.Replace("CDXC", "LDXL");
				result = result.Replace("CDVC", "LDVL");
				result = result.Replace("CMXC", "LMXL");
				result = result.Replace("XCIX", "VCIV");
				result = result.Replace("XLIX", "VLIV");
			}
			if (form > 1)
			{
				result = result.Replace("XLIX", "IL");
				result = result.Replace("XCIX", "IC");
				result = result.Replace("CDXC", "XD");
				result = result.Replace("CDVC", "XDV");
				result = result.Replace("CDIC", "XDIX");
				result = result.Replace("LMVL", "XMV");
				result = result.Replace("CMIC", "XMIX");
				result = result.Replace("CMXC", "XM");
			}
			if (form > 2)
			{
				result = result.Replace("XDV", "VD");
				result = result.Replace("XDIX", "VDIV");
				result = result.Replace("XMV", "VM");
				result = result.Replace("XMIX", "VMIV");
			}
			if (form == 4)
			{
				result = result.Replace("VDIV", "ID");
				result = result.Replace("VMIV", "IM");
			}
			return result;
		}

		// Token: 0x04000368 RID: 872
		public static int[] VALUES = new int[]
		{
			1000,
			900,
			500,
			400,
			100,
			90,
			50,
			40,
			10,
			9,
			5,
			4,
			1
		};

		// Token: 0x04000369 RID: 873
		public static string[] ROMAN = new string[]
		{
			"M",
			"CM",
			"D",
			"CD",
			"C",
			"XC",
			"L",
			"XL",
			"X",
			"IX",
			"V",
			"IV",
			"I"
		};
	}
}
