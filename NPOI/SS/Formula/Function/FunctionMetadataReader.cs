using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace NPOI.SS.Formula.Function
{
	// Token: 0x020004C4 RID: 1220
	internal class FunctionMetadataReader
	{
		// Token: 0x06002A7C RID: 10876 RVA: 0x00089898 File Offset: 0x00087A98
		public static FunctionMetadataRegistry CreateRegistry()
		{
			FunctionMetadataRegistry result;
			using (StreamReader streamReader = new StreamReader(typeof(FunctionMetadataReader).Assembly.GetManifestResourceStream("functionMetadata.txt")))
			{
				FunctionDataBuilder functionDataBuilder = new FunctionDataBuilder(400);
				try
				{
					for (;;)
					{
						string text = streamReader.ReadLine();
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
				}
				catch (IOException)
				{
					throw;
				}
				result = functionDataBuilder.Build();
			}
			return result;
		}

		// Token: 0x06002A7D RID: 10877 RVA: 0x00089940 File Offset: 0x00087B40
		private static void ProcessLine(FunctionDataBuilder fdb, string line)
		{
			Regex regex = new Regex("\\t");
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

		// Token: 0x06002A7E RID: 10878 RVA: 0x000899D6 File Offset: 0x00087BD6
		private static byte ParseReturnTypeCode(string code)
		{
			if (code.Length == 0)
			{
				return 0;
			}
			return FunctionMetadataReader.ParseOperandTypeCode(code);
		}

		// Token: 0x06002A7F RID: 10879 RVA: 0x000899E8 File Offset: 0x00087BE8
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
			Regex regex = new Regex("\\s");
			string[] array = regex.Split(codes);
			int num = array.Length;
			if ("...".Equals(array[num - 1]))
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

		// Token: 0x06002A80 RID: 10880 RVA: 0x00089A64 File Offset: 0x00087C64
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

		// Token: 0x06002A81 RID: 10881 RVA: 0x00089A8C File Offset: 0x00087C8C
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

		// Token: 0x06002A82 RID: 10882 RVA: 0x00089B14 File Offset: 0x00087D14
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

		// Token: 0x06002A83 RID: 10883 RVA: 0x00089B74 File Offset: 0x00087D74
		private static int ParseInt(string valStr)
		{
			return int.Parse(valStr, CultureInfo.InvariantCulture);
		}

		// Token: 0x040013DE RID: 5086
		private const string METADATA_FILE_NAME = "functionMetadata.txt";

		// Token: 0x040013DF RID: 5087
		private const string ELLIPSIS = "...";

		// Token: 0x040013E0 RID: 5088
		private const string TAB_DELIM_PATTERN = "\\t";

		// Token: 0x040013E1 RID: 5089
		private const string SPACE_DELIM_PATTERN = "\\s";

		// Token: 0x040013E2 RID: 5090
		private static readonly byte[] EMPTY_BYTE_ARRAY = new byte[0];

		// Token: 0x040013E3 RID: 5091
		private static readonly string[] DIGIT_ENDING_FUNCTION_NAMES = new string[]
		{
			"LOG10",
			"ATAN2",
			"DAYS360",
			"SUMXMY2",
			"SUMX2MY2",
			"SUMX2PY2"
		};

		// Token: 0x040013E4 RID: 5092
		private static List<string> DIGIT_ENDING_FUNCTION_NAMES_Set = new List<string>(FunctionMetadataReader.DIGIT_ENDING_FUNCTION_NAMES);
	}
}
