using System;
using System.Text;
using NPOI.SS.UserModel;

namespace NPOI.SS.Util
{
	// Token: 0x02000572 RID: 1394
	public class WorkbookUtil
	{
		// Token: 0x06002EAD RID: 11949 RVA: 0x000953BE File Offset: 0x000935BE
		public static string CreateSafeSheetName(string nameProposal)
		{
			return WorkbookUtil.CreateSafeSheetName(nameProposal, ' ');
		}

		// Token: 0x06002EAE RID: 11950 RVA: 0x000953C8 File Offset: 0x000935C8
		public static string CreateSafeSheetName(string nameProposal, char replaceChar)
		{
			if (nameProposal == null)
			{
				return "null";
			}
			if (nameProposal.Length < 1)
			{
				return "empty";
			}
			int num = Math.Min(31, nameProposal.Length);
			string value = nameProposal.Substring(0, num);
			StringBuilder stringBuilder = new StringBuilder(value);
			int i = 0;
			while (i < num)
			{
				char c = stringBuilder[i];
				char c2 = c;
				if (c2 <= '*')
				{
					if (c2 <= '\u0003')
					{
						if (c2 == '\0' || c2 == '\u0003')
						{
							goto IL_A1;
						}
					}
					else if (c2 != '\'')
					{
						if (c2 == '*')
						{
							goto IL_A1;
						}
					}
					else if (i == 0 || i == num - 1)
					{
						stringBuilder[i] = replaceChar;
					}
				}
				else if (c2 <= ':')
				{
					if (c2 == '/' || c2 == ':')
					{
						goto IL_A1;
					}
				}
				else
				{
					if (c2 == '?')
					{
						goto IL_A1;
					}
					switch (c2)
					{
					case '[':
					case '\\':
					case ']':
						goto IL_A1;
					}
				}
				IL_BC:
				i++;
				continue;
				IL_A1:
				stringBuilder[i] = replaceChar;
				goto IL_BC;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002EAF RID: 11951 RVA: 0x000954A4 File Offset: 0x000936A4
		public static void ValidateSheetName(string sheetName)
		{
			if (sheetName == null)
			{
				throw new ArgumentException("sheetName must not be null");
			}
			int length = sheetName.Length;
			if (length < 1 || length > 31)
			{
				throw new ArgumentException("sheetName '" + sheetName + "' is invalid - character count MUST be greater than or equal to 1 and less than or equal to 31");
			}
			int i = 0;
			while (i < length)
			{
				char c = sheetName[i];
				char c2 = c;
				if (c2 <= '/')
				{
					if (c2 == '*' || c2 == '/')
					{
						goto IL_77;
					}
				}
				else
				{
					if (c2 == ':' || c2 == '?')
					{
						goto IL_77;
					}
					switch (c2)
					{
					case '[':
					case '\\':
					case ']':
						goto IL_77;
					}
				}
				i++;
				continue;
				IL_77:
				throw new ArgumentException(string.Concat(new object[]
				{
					"Invalid char (",
					c,
					") found at index (",
					i,
					") in sheet name '",
					sheetName,
					"'"
				}));
			}
			if (sheetName[0] == '\'' || sheetName[length - 1] == '\'')
			{
				throw new ArgumentException("Invalid sheet name '" + sheetName + "'. Sheet names must not begin or end with (').");
			}
		}

		// Token: 0x06002EB0 RID: 11952 RVA: 0x000955B4 File Offset: 0x000937B4
		public static void ValidateSheetState(SheetState state)
		{
			switch (state)
			{
			case SheetState.Visible:
			case SheetState.Hidden:
			case SheetState.VeryHidden:
				return;
			default:
				throw new ArgumentException("Ivalid sheet state : " + state + "\nSheet state must beone of the Workbook.SHEET_STATE_* constants");
			}
		}
	}
}
