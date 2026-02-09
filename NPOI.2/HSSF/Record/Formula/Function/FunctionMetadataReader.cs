using System;
using System.Collections;
using System.IO;
using System.Text.RegularExpressions;

namespace NPOI.HSSF.Record.Formula.Function
{
	// Token: 0x02000138 RID: 312
	internal class FunctionMetadataReader
	{
		// Token: 0x06000B46 RID: 2886 RVA: 0x0001ADB0 File Offset: 0x00018FB0
		static FunctionMetadataReader()
		{
			for (int i = 0; i < FunctionMetadataReader.DIGIT_ENDING_FUNCTION_NAMES.Length; i++)
			{
				FunctionMetadataReader.DIGIT_ENDING_FUNCTION_NAMES_Set.Add(FunctionMetadataReader.DIGIT_ENDING_FUNCTION_NAMES[i]);
			}
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x0001AE54 File Offset: 0x00019054
		public static FunctionMetadataRegistry CreateRegistry()
		{
			StringReader stringReader = new StringReader(Resource1.functionMetadata);
			FunctionDataBuilder functionDataBuilder = new FunctionDataBuilder(400);
			try
			{
				for (;;)
				{
					string text = stringReader.ReadLine();
					if (text == null)
					{
						break;
					}
					if (text.Length >= 1 && text[0] != '#')
					{
						string text2 = text.Trim();
						if (text2.Length >= 1)
						{
							FunctionMetadataReader.ProcessLine(functionDataBuilder, text);
						}
					}
				}
				stringReader.Close();
			}
			catch (IOException)
			{
				throw;
			}
			return functionDataBuilder.Build();
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x0001AED0 File Offset: 0x000190D0
		private static void ProcessLine(FunctionDataBuilder fdb, string line)
		{
			Regex regex = new Regex(FunctionMetadataReader.TAB_DELIM_PATTERN);
			string[] array = regex.Split(line);
			if (array.Length != 8)
			{
				throw new Exception("Bad line format '" + line + "' - expected 8 data fields");
			}
			int functionIndex = FunctionMetadataReader.ParseInt(array[0]);
			string functionName = array[1];
			int minParams = FunctionMetadataReader.ParseInt(array[2]);
			int maxParams = FunctionMetadataReader.ParseInt(array[3]);
			byte returnClassCode = FunctionMetadataReader.ParseReturnTypeCode(array[4]);
			byte[] parameterClassCodes = FunctionMetadataReader.ParseOperandTypeCodes(array[5]);
			bool hasFootnote = array[7].Length > 0;
			FunctionMetadataReader.ValidateFunctionName(functionName);
			fdb.Add(functionIndex, functionName, minParams, maxParams, returnClassCode, parameterClassCodes, hasFootnote);
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x0001AF66 File Offset: 0x00019166
		private static byte ParseReturnTypeCode(string code)
		{
			if (code.Length == 0)
			{
				return 0;
			}
			return FunctionMetadataReader.ParseOperandTypeCode(code);
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x0001AF78 File Offset: 0x00019178
		private static byte[] ParseOperandTypeCodes(string codes)
		{
			if (codes.Length < 1)
			{
				return FunctionMetadataReader.EMPTY_BYTE_ARRAY;
			}
			if (FunctionMetadataReader.IsDash(codes))
			{
				return FunctionMetadataReader.EMPTY_BYTE_ARRAY;
			}
			Regex regex = new Regex(FunctionMetadataReader.SPACE_DELIM_PATTERN);
			string[] array = regex.Split(codes);
			int num = array.Length;
			if (FunctionMetadataReader.ELLIPSIS.Equals(array[num - 1]))
			{
				num--;
			}
			byte[] array2 = new byte[num];
			for (int i = 0; i < num; i++)
			{
				array2[i] = FunctionMetadataReader.ParseOperandTypeCode(array[i]);
			}
			return array2;
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x0001AFF4 File Offset: 0x000191F4
		private static bool IsDash(string codes)
		{
			if (codes.Length == 1)
			{
				char c = codes[0];
				if (c == '-')
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x0001B01C File Offset: 0x0001921C
		private static byte ParseOperandTypeCode(string code)
		{
			if (code.Length != 1)
			{
				throw new Exception("Bad operand type code format '" + code + "' expected single char");
			}
			char c = code[0];
			if (c == 'A')
			{
				return 64;
			}
			if (c == 'R')
			{
				return 0;
			}
			if (c == 'V')
			{
				return 32;
			}
			throw new ArgumentException(string.Concat(new object[]
			{
				"Unexpected operand type code '",
				code,
				"' (",
				(int)code[0],
				")"
			}));
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x0001B0A4 File Offset: 0x000192A4
		private static void ValidateFunctionName(string functionName)
		{
			int length = functionName.Length;
			int num = length - 1;
			if (!char.IsDigit(functionName[num]))
			{
				return;
			}
			while (num >= 0 && char.IsDigit(functionName[num]))
			{
				num--;
			}
			if (FunctionMetadataReader.DIGIT_ENDING_FUNCTION_NAMES_Set.Contains(functionName))
			{
				return;
			}
			throw new Exception("Invalid function name '" + functionName + "' (is footnote number incorrectly Appended)");
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x0001B104 File Offset: 0x00019304
		private static int ParseInt(string valStr)
		{
			return int.Parse(valStr);
		}

		// Token: 0x0400043F RID: 1087
		private static string ELLIPSIS = "...";

		// Token: 0x04000440 RID: 1088
		private static string TAB_DELIM_PATTERN = "\\t";

		// Token: 0x04000441 RID: 1089
		private static string SPACE_DELIM_PATTERN = "\\s";

		// Token: 0x04000442 RID: 1090
		private static byte[] EMPTY_BYTE_ARRAY = new byte[0];

		// Token: 0x04000443 RID: 1091
		private static string[] DIGIT_ENDING_FUNCTION_NAMES = new string[]
		{
			"LOG10",
			"ATAN2",
			"DAYS360",
			"SUMXMY2",
			"SUMX2MY2",
			"SUMX2PY2"
		};

		// Token: 0x04000444 RID: 1092
		private static ArrayList DIGIT_ENDING_FUNCTION_NAMES_Set = new ArrayList();
	}
}
