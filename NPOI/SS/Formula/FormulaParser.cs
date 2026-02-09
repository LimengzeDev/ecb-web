using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using NPOI.SS.Formula.Constant;
using NPOI.SS.Formula.Function;
using NPOI.SS.Formula.PTG;
using NPOI.SS.Util;

namespace NPOI.SS.Formula
{
	// Token: 0x02000403 RID: 1027
	public class FormulaParser
	{
		// Token: 0x060027BD RID: 10173 RVA: 0x0007FF5C File Offset: 0x0007E15C
		public FormulaParser(string formula, IFormulaParsingWorkbook book, int sheetIndex)
		{
			this.formulaString = formula;
			this._pointer = 0;
			this._book = book;
			FormulaParser._ssVersion = ((book == null) ? SpreadsheetVersion.EXCEL97 : book.GetSpreadsheetVersion());
			this.formulaLength = this.formulaString.Length;
			this._sheetIndex = sheetIndex;
		}

		// Token: 0x060027BE RID: 10174 RVA: 0x0007FFBC File Offset: 0x0007E1BC
		public static Ptg[] Parse(string formula, IFormulaParsingWorkbook book)
		{
			return FormulaParser.Parse(formula, book, FormulaType.Cell);
		}

		// Token: 0x060027BF RID: 10175 RVA: 0x0007FFC8 File Offset: 0x0007E1C8
		public static Ptg[] Parse(string formula, IFormulaParsingWorkbook workbook, FormulaType formulaType, int sheetIndex)
		{
			FormulaParser formulaParser = new FormulaParser(formula, workbook, sheetIndex);
			formulaParser.Parse();
			return formulaParser.GetRPNPtg(formulaType);
		}

		// Token: 0x060027C0 RID: 10176 RVA: 0x0007FFEB File Offset: 0x0007E1EB
		public static Ptg[] Parse(string formula, IFormulaParsingWorkbook workbook, FormulaType formulaType)
		{
			return FormulaParser.Parse(formula, workbook, formulaType, -1);
		}

		// Token: 0x060027C1 RID: 10177 RVA: 0x0007FFF8 File Offset: 0x0007E1F8
		private void GetChar()
		{
			if (this._pointer > this.formulaLength)
			{
				throw new Exception("too far");
			}
			if (this._pointer < this.formulaLength)
			{
				this.look = this.formulaString[this._pointer];
			}
			else
			{
				this.look = '\0';
			}
			this._pointer++;
		}

		// Token: 0x060027C2 RID: 10178 RVA: 0x0008005C File Offset: 0x0007E25C
		private Exception expected(string s)
		{
			string msg;
			if (this.look == '=' && this.formulaString.Substring(0, this._pointer - 1).Trim().Length < 1)
			{
				msg = "The specified formula '" + this.formulaString + "' starts with an equals sign which is not allowed.";
			}
			else
			{
				msg = string.Concat(new object[]
				{
					"Parse error near char ",
					this._pointer - 1,
					" '",
					this.look,
					"' in specified formula '",
					this.formulaString,
					"'. Expected ",
					s
				});
			}
			return new FormulaParseException(msg);
		}

		// Token: 0x060027C3 RID: 10179 RVA: 0x0008010B File Offset: 0x0007E30B
		private static bool IsAlpha(char c)
		{
			return char.IsLetter(c) || c == '$' || c == '_';
		}

		// Token: 0x060027C4 RID: 10180 RVA: 0x00080121 File Offset: 0x0007E321
		private static bool IsDigit(char c)
		{
			return char.IsDigit(c);
		}

		// Token: 0x060027C5 RID: 10181 RVA: 0x00080129 File Offset: 0x0007E329
		private static bool IsAlNum(char c)
		{
			return FormulaParser.IsAlpha(c) || FormulaParser.IsDigit(c);
		}

		// Token: 0x060027C6 RID: 10182 RVA: 0x0008013B File Offset: 0x0007E33B
		private static bool IsWhite(char c)
		{
			return c == ' ' || c == '\t' || c == '\r' || c == '\n';
		}

		// Token: 0x060027C7 RID: 10183 RVA: 0x00080153 File Offset: 0x0007E353
		private void SkipWhite()
		{
			while (FormulaParser.IsWhite(this.look))
			{
				this.GetChar();
			}
		}

		// Token: 0x060027C8 RID: 10184 RVA: 0x0008016A File Offset: 0x0007E36A
		private void Match(char x)
		{
			if (this.look != x)
			{
				throw this.expected("'" + x + "'");
			}
			this.GetChar();
		}

		// Token: 0x060027C9 RID: 10185 RVA: 0x00080198 File Offset: 0x0007E398
		private string ParseUnquotedIdentifier()
		{
			if (this.look == '\'')
			{
				throw this.expected("unquoted identifier");
			}
			StringBuilder stringBuilder = new StringBuilder();
			while (char.IsLetterOrDigit(this.look) || this.look == '.')
			{
				stringBuilder.Append(this.look);
				this.GetChar();
			}
			if (stringBuilder.Length < 1)
			{
				return null;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060027CA RID: 10186 RVA: 0x00080200 File Offset: 0x0007E400
		private string GetNum()
		{
			StringBuilder stringBuilder = new StringBuilder();
			while (FormulaParser.IsDigit(this.look))
			{
				stringBuilder.Append(this.look);
				this.GetChar();
			}
			if (stringBuilder.Length != 0)
			{
				return stringBuilder.ToString();
			}
			return null;
		}

		// Token: 0x060027CB RID: 10187 RVA: 0x00080248 File Offset: 0x0007E448
		private ParseNode ParseRangeExpression()
		{
			ParseNode parseNode = this.ParseRangeable();
			bool flag = false;
			while (this.look == ':')
			{
				int pointer = this._pointer;
				this.GetChar();
				ParseNode parseNode2 = this.ParseRangeable();
				this.CheckValidRangeOperand("LHS", pointer, parseNode);
				this.CheckValidRangeOperand("RHS", pointer, parseNode2);
				ParseNode[] children = new ParseNode[]
				{
					parseNode,
					parseNode2
				};
				parseNode = new ParseNode(RangePtg.instance, children);
				flag = true;
			}
			if (flag)
			{
				return FormulaParser.AugmentWithMemPtg(parseNode);
			}
			return parseNode;
		}

		// Token: 0x060027CC RID: 10188 RVA: 0x000802C8 File Offset: 0x0007E4C8
		private static ParseNode AugmentWithMemPtg(ParseNode root)
		{
			Ptg token;
			if (FormulaParser.NeedsMemFunc(root))
			{
				token = new MemFuncPtg(root.EncodedSize);
			}
			else
			{
				token = new MemAreaPtg(root.EncodedSize);
			}
			return new ParseNode(token, root);
		}

		// Token: 0x060027CD RID: 10189 RVA: 0x00080300 File Offset: 0x0007E500
		private static bool NeedsMemFunc(ParseNode root)
		{
			Ptg token = root.GetToken();
			if (token is AbstractFunctionPtg)
			{
				return true;
			}
			if (token is IExternSheetReferenceToken)
			{
				return true;
			}
			if (token is NamePtg || token is NameXPtg)
			{
				return true;
			}
			if (token is OperationPtg || token is ParenthesisPtg)
			{
				foreach (ParseNode root2 in root.GetChildren())
				{
					if (FormulaParser.NeedsMemFunc(root2))
					{
						return true;
					}
				}
				return false;
			}
			return !(token is OperandPtg) && token is OperationPtg;
		}

		// Token: 0x060027CE RID: 10190 RVA: 0x00080390 File Offset: 0x0007E590
		private string ParseAsName()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!char.IsLetter(this.look) && this.look != '_')
			{
				throw this.expected("number, string, or defined name");
			}
			while (FormulaParser.IsValidDefinedNameChar(this.look))
			{
				stringBuilder.Append(this.look);
				this.GetChar();
			}
			this.SkipWhite();
			return stringBuilder.ToString();
		}

		// Token: 0x060027CF RID: 10191 RVA: 0x000803F4 File Offset: 0x0007E5F4
		private static bool IsValidDefinedNameChar(char ch)
		{
			if (char.IsLetterOrDigit(ch))
			{
				return true;
			}
			if (ch <= '?')
			{
				if (ch != '.' && ch != '?')
				{
					return false;
				}
			}
			else if (ch != '\\' && ch != '_')
			{
				return false;
			}
			return true;
		}

		// Token: 0x060027D0 RID: 10192 RVA: 0x0008042C File Offset: 0x0007E62C
		private void CheckValidRangeOperand(string sideName, int currentParsePosition, ParseNode pn)
		{
			if (!this.IsValidRangeOperand(pn))
			{
				throw new FormulaParseException(string.Concat(new object[]
				{
					"The ",
					sideName,
					" of the range operator ':' at position ",
					currentParsePosition,
					" is not a proper reference."
				}));
			}
		}

		// Token: 0x060027D1 RID: 10193 RVA: 0x0008047C File Offset: 0x0007E67C
		private bool IsValidRangeOperand(ParseNode a)
		{
			Ptg token = a.GetToken();
			if (token is OperandPtg)
			{
				return true;
			}
			if (token is AbstractFunctionPtg)
			{
				AbstractFunctionPtg abstractFunctionPtg = (AbstractFunctionPtg)token;
				byte defaultOperandClass = abstractFunctionPtg.DefaultOperandClass;
				return 0 == defaultOperandClass;
			}
			if (token is ValueOperatorPtg)
			{
				return false;
			}
			if (token is OperationPtg)
			{
				return true;
			}
			if (token is ParenthesisPtg)
			{
				return this.IsValidRangeOperand(a.GetChildren()[0]);
			}
			return token == ErrPtg.REF_INVALID;
		}

		// Token: 0x060027D2 RID: 10194 RVA: 0x000804EC File Offset: 0x0007E6EC
		private ParseNode ParseRangeable()
		{
			this.SkipWhite();
			int pointer = this._pointer;
			SheetIdentifier sheetIdentifier = this.ParseSheetName();
			if (sheetIdentifier == null)
			{
				this.ResetPointer(pointer);
			}
			else
			{
				this.SkipWhite();
				pointer = this._pointer;
			}
			FormulaParser.SimpleRangePart simpleRangePart = this.ParseSimpleRangePart();
			if (simpleRangePart == null)
			{
				if (sheetIdentifier == null)
				{
					return this.ParseNonRange(pointer);
				}
				if (this.look == '#')
				{
					return new ParseNode(ErrPtg.ValueOf(this.ParseErrorLiteral()));
				}
				string text = this.ParseAsName();
				if (text.Length == 0)
				{
					throw new FormulaParseException("Cell reference or Named Range expected after sheet name at index " + this._pointer + ".");
				}
				Ptg nameXPtg = this._book.GetNameXPtg(text, sheetIdentifier);
				if (nameXPtg == null)
				{
					throw new FormulaParseException(string.Concat(new string[]
					{
						"Specified name '",
						text,
						"' for sheet ",
						sheetIdentifier.AsFormulaString(),
						" not found"
					}));
				}
				return new ParseNode(nameXPtg);
			}
			else
			{
				bool flag = FormulaParser.IsWhite(this.look);
				if (flag)
				{
					this.SkipWhite();
				}
				if (this.look == ':')
				{
					int pointer2 = this._pointer;
					this.GetChar();
					this.SkipWhite();
					FormulaParser.SimpleRangePart simpleRangePart2 = this.ParseSimpleRangePart();
					if (simpleRangePart2 != null && !simpleRangePart.IsCompatibleForArea(simpleRangePart2))
					{
						simpleRangePart2 = null;
					}
					if (simpleRangePart2 != null)
					{
						return this.CreateAreaRefParseNode(sheetIdentifier, simpleRangePart, simpleRangePart2);
					}
					this.ResetPointer(pointer2);
					if (!simpleRangePart.IsCell)
					{
						string str;
						if (sheetIdentifier == null)
						{
							str = "";
						}
						else
						{
							str = "'" + sheetIdentifier.SheetId.Name + '!';
						}
						throw new FormulaParseException(str + simpleRangePart.Rep + "' is not a proper reference.");
					}
					return this.CreateAreaRefParseNode(sheetIdentifier, simpleRangePart, simpleRangePart2);
				}
				else if (this.look == '.')
				{
					this.GetChar();
					int num = 1;
					while (this.look == '.')
					{
						num++;
						this.GetChar();
					}
					bool flag2 = FormulaParser.IsWhite(this.look);
					this.SkipWhite();
					FormulaParser.SimpleRangePart simpleRangePart3 = this.ParseSimpleRangePart();
					string str2 = this.formulaString.Substring(pointer - 1, this._pointer - pointer);
					if (simpleRangePart3 == null)
					{
						if (sheetIdentifier != null)
						{
							throw new FormulaParseException("Complete area reference expected after sheet name at index " + this._pointer + ".");
						}
						return this.ParseNonRange(pointer);
					}
					else if (flag || flag2)
					{
						if (simpleRangePart.IsRowOrColumn || simpleRangePart3.IsRowOrColumn)
						{
							throw new FormulaParseException("Dotted range (full row or column) expression '" + str2 + "' must not contain whitespace.");
						}
						return this.CreateAreaRefParseNode(sheetIdentifier, simpleRangePart, simpleRangePart3);
					}
					else
					{
						if (num == 1 && simpleRangePart.IsRow && simpleRangePart3.IsRow)
						{
							return this.ParseNonRange(pointer);
						}
						if ((simpleRangePart.IsRowOrColumn || simpleRangePart3.IsRowOrColumn) && num != 2)
						{
							throw new FormulaParseException("Dotted range (full row or column) expression '" + str2 + "' must have exactly 2 dots.");
						}
						return this.CreateAreaRefParseNode(sheetIdentifier, simpleRangePart, simpleRangePart3);
					}
				}
				else
				{
					if (simpleRangePart.IsCell && this.IsValidCellReference(simpleRangePart.Rep))
					{
						return this.CreateAreaRefParseNode(sheetIdentifier, simpleRangePart, null);
					}
					if (sheetIdentifier != null)
					{
						throw new FormulaParseException("Second part of cell reference expected after sheet name at index " + this._pointer + ".");
					}
					return this.ParseNonRange(pointer);
				}
			}
		}

		// Token: 0x060027D3 RID: 10195 RVA: 0x00080810 File Offset: 0x0007EA10
		private ParseNode ParseNonRange(int savePointer)
		{
			this.ResetPointer(savePointer);
			if (char.IsDigit(this.look))
			{
				return new ParseNode(this.ParseNumber());
			}
			if (this.look == '"')
			{
				return new ParseNode(new StringPtg(this.ParseStringLiteral()));
			}
			string text = this.ParseAsName();
			if (this.look == '(')
			{
				return this.Function(text);
			}
			if (text.Equals("TRUE", StringComparison.OrdinalIgnoreCase) || text.Equals("FALSE", StringComparison.OrdinalIgnoreCase))
			{
				return new ParseNode(new BoolPtg(text.ToUpper()));
			}
			if (this._book == null)
			{
				throw new InvalidOperationException("Need book to evaluate name '" + text + "'");
			}
			IEvaluationName name = this._book.GetName(text, this._sheetIndex);
			if (name == null)
			{
				throw new FormulaParseException("Specified named range '" + text + "' does not exist in the current workbook.");
			}
			if (name.IsRange)
			{
				return new ParseNode(name.CreatePtg());
			}
			throw new FormulaParseException("Specified name '" + text + "' is not a range as expected.");
		}

		// Token: 0x060027D4 RID: 10196 RVA: 0x00080914 File Offset: 0x0007EB14
		private int GetSheetExtIx(SheetIdentifier sheetIden)
		{
			int result;
			if (sheetIden == null)
			{
				result = int.MaxValue;
			}
			else
			{
				string name = sheetIden.SheetId.Name;
				if (sheetIden.BookName == null)
				{
					result = this._book.GetExternalSheetIndex(name);
				}
				else
				{
					result = this._book.GetExternalSheetIndex(sheetIden.BookName, name);
				}
			}
			return result;
		}

		// Token: 0x060027D5 RID: 10197 RVA: 0x00080964 File Offset: 0x0007EB64
		private ParseNode CreateAreaRefParseNode(SheetIdentifier sheetIden, FormulaParser.SimpleRangePart part1, FormulaParser.SimpleRangePart part2)
		{
			Ptg token;
			if (part2 == null)
			{
				CellReference cellReference = part1.CellReference;
				if (sheetIden == null)
				{
					token = new RefPtg(cellReference);
				}
				else
				{
					token = this._book.Get3DReferencePtg(cellReference, sheetIden);
				}
			}
			else
			{
				AreaReference areaReference = FormulaParser.CreateAreaRef(part1, part2);
				if (sheetIden == null)
				{
					token = new AreaPtg(areaReference);
				}
				else
				{
					token = this._book.Get3DReferencePtg(areaReference, sheetIden);
				}
			}
			return new ParseNode(token);
		}

		// Token: 0x060027D6 RID: 10198 RVA: 0x000809C0 File Offset: 0x0007EBC0
		private static AreaReference CreateAreaRef(FormulaParser.SimpleRangePart part1, FormulaParser.SimpleRangePart part2)
		{
			if (!part1.IsCompatibleForArea(part2))
			{
				throw new FormulaParseException(string.Concat(new string[]
				{
					"has incompatible parts: '",
					part1.Rep,
					"' and '",
					part2.Rep,
					"'."
				}));
			}
			if (part1.IsRow)
			{
				return AreaReference.GetWholeRow(part1.Rep, part2.Rep);
			}
			if (part1.IsColumn)
			{
				return AreaReference.GetWholeColumn(part1.Rep, part2.Rep);
			}
			return new AreaReference(part1.CellReference, part2.CellReference);
		}

		// Token: 0x060027D7 RID: 10199 RVA: 0x00080A58 File Offset: 0x0007EC58
		private FormulaParser.SimpleRangePart ParseSimpleRangePart()
		{
			int i = this._pointer - 1;
			bool flag = false;
			bool flag2 = false;
			while (i < this.formulaLength)
			{
				char c = this.formulaString[i];
				if (char.IsDigit(c))
				{
					flag = true;
				}
				else if (char.IsLetter(c))
				{
					flag2 = true;
				}
				else if (c != '$' && c != '_')
				{
					break;
				}
				i++;
			}
			if (i <= this._pointer - 1)
			{
				return null;
			}
			string text = this.formulaString.Substring(this._pointer - 1, i - this._pointer + 1);
			Regex regex = new Regex(this.CELL_REF_PATTERN);
			if (!regex.IsMatch(text))
			{
				return null;
			}
			if (flag2 && flag)
			{
				if (!this.IsValidCellReference(text))
				{
					return null;
				}
			}
			else if (flag2)
			{
				if (!CellReference.IsColumnWithnRange(text.Replace("$", ""), FormulaParser._ssVersion))
				{
					return null;
				}
			}
			else
			{
				if (flag)
				{
					int num;
					try
					{
						num = int.Parse(text.Replace("$", ""), CultureInfo.InvariantCulture);
					}
					catch (Exception)
					{
						return null;
					}
					if (num < 1 || num > FormulaParser._ssVersion.MaxRows)
					{
						return null;
					}
					goto IL_104;
				}
				return null;
			}
			IL_104:
			this.ResetPointer(i + 1);
			return new FormulaParser.SimpleRangePart(text, flag2, flag);
		}

		// Token: 0x060027D8 RID: 10200 RVA: 0x00080B90 File Offset: 0x0007ED90
		private static Ptg ReduceRangeExpression(Ptg ptgA, Ptg ptgB)
		{
			if (!(ptgB is RefPtg))
			{
				return null;
			}
			RefPtg refPtg = (RefPtg)ptgB;
			if (ptgA is RefPtg)
			{
				RefPtg refPtg2 = (RefPtg)ptgA;
				return new AreaPtg(refPtg2.Row, refPtg.Row, refPtg2.Column, refPtg.Column, refPtg2.IsRowRelative, refPtg.IsRowRelative, refPtg2.IsColRelative, refPtg.IsColRelative);
			}
			if (ptgA is Ref3DPtg)
			{
				Ref3DPtg ref3DPtg = (Ref3DPtg)ptgA;
				return new Area3DPtg(ref3DPtg.Row, refPtg.Row, ref3DPtg.Column, refPtg.Column, ref3DPtg.IsRowRelative, refPtg.IsRowRelative, ref3DPtg.IsColRelative, refPtg.IsColRelative, ref3DPtg.ExternSheetIndex);
			}
			return null;
		}

		// Token: 0x060027D9 RID: 10201 RVA: 0x00080C40 File Offset: 0x0007EE40
		private SheetIdentifier ParseSheetName()
		{
			string text;
			if (this.look == '[')
			{
				StringBuilder stringBuilder = new StringBuilder();
				this.GetChar();
				while (this.look != ']')
				{
					stringBuilder.Append(this.look);
					this.GetChar();
				}
				this.GetChar();
				text = stringBuilder.ToString();
			}
			else
			{
				text = null;
			}
			if (this.look == '\'')
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				this.Match('\'');
				bool flag = this.look == '\'';
				while (!flag)
				{
					stringBuilder2.Append(this.look);
					this.GetChar();
					if (this.look == '\'')
					{
						this.Match('\'');
						flag = (this.look != '\'');
					}
				}
				NameIdentifier nameIdentifier = new NameIdentifier(stringBuilder2.ToString(), true);
				this.SkipWhite();
				if (this.look == '!')
				{
					this.GetChar();
					return new SheetIdentifier(text, nameIdentifier);
				}
				if (this.look == ':')
				{
					return this.ParseSheetRange(text, nameIdentifier);
				}
				return null;
			}
			else if (this.look == '_' || char.IsLetter(this.look))
			{
				StringBuilder stringBuilder3 = new StringBuilder();
				while (this.IsUnquotedSheetNameChar(this.look))
				{
					stringBuilder3.Append(this.look);
					this.GetChar();
				}
				NameIdentifier nameIdentifier2 = new NameIdentifier(stringBuilder3.ToString(), false);
				this.SkipWhite();
				if (this.look == '!')
				{
					this.GetChar();
					return new SheetIdentifier(text, nameIdentifier2);
				}
				if (this.look == ':')
				{
					return this.ParseSheetRange(text, nameIdentifier2);
				}
				return null;
			}
			else
			{
				if (this.look == '!' && text != null)
				{
					this.GetChar();
					return new SheetIdentifier(text, null);
				}
				return null;
			}
		}

		// Token: 0x060027DA RID: 10202 RVA: 0x00080DD8 File Offset: 0x0007EFD8
		private SheetIdentifier ParseSheetRange(string bookname, NameIdentifier sheet1Name)
		{
			this.GetChar();
			SheetIdentifier sheetIdentifier = this.ParseSheetName();
			if (sheetIdentifier != null)
			{
				return new SheetRangeIdentifier(bookname, sheet1Name, sheetIdentifier._sheetIdentifier);
			}
			return null;
		}

		// Token: 0x060027DB RID: 10203 RVA: 0x00080E04 File Offset: 0x0007F004
		private bool IsUnquotedSheetNameChar(char ch)
		{
			return char.IsLetterOrDigit(ch) || (ch == '.' || ch == '_');
		}

		// Token: 0x060027DC RID: 10204 RVA: 0x00080E2A File Offset: 0x0007F02A
		private void ResetPointer(int ptr)
		{
			this._pointer = ptr;
			if (this._pointer <= this.formulaLength)
			{
				this.look = this.formulaString[this._pointer - 1];
				return;
			}
			this.look = '\0';
		}

		// Token: 0x060027DD RID: 10205 RVA: 0x00080E64 File Offset: 0x0007F064
		private bool IsValidCellReference(string str)
		{
			bool flag = CellReference.ClassifyCellReference(str, FormulaParser._ssVersion) == NameType.Cell;
			if (flag)
			{
				bool flag2 = FunctionMetadataRegistry.GetFunctionByName(str.ToUpper()) != null;
				if (flag2)
				{
					int pointer = this._pointer;
					this.ResetPointer(this._pointer + str.Length);
					this.SkipWhite();
					flag = (this.look != '(');
					this.ResetPointer(pointer);
				}
			}
			return flag;
		}

		// Token: 0x060027DE RID: 10206 RVA: 0x00080ED0 File Offset: 0x0007F0D0
		private ParseNode Function(string name)
		{
			Ptg ptg = null;
			if (!AbstractFunctionPtg.IsBuiltInFunctionName(name))
			{
				if (this._book == null)
				{
					throw new InvalidOperationException("Need book to evaluate name '" + name + "'");
				}
				IEvaluationName name2 = this._book.GetName(name, this._sheetIndex);
				if (name2 == null)
				{
					ptg = this._book.GetNameXPtg(name, null);
					if (ptg == null)
					{
						throw new FormulaParseException("Name '" + name + "' is completely unknown in the current workbook");
					}
				}
				else
				{
					if (!name2.IsFunctionName)
					{
						throw new FormulaParseException("Attempt To use name '" + name + "' as a Function, but defined name in workbook does not refer To a Function");
					}
					ptg = name2.CreatePtg();
				}
			}
			this.Match('(');
			ParseNode[] args = this.Arguments();
			this.Match(')');
			return this.GetFunction(name, ptg, args);
		}

		// Token: 0x060027DF RID: 10207 RVA: 0x00080F8C File Offset: 0x0007F18C
		private ParseNode GetFunction(string name, Ptg namePtg, ParseNode[] args)
		{
			FunctionMetadata functionByName = FunctionMetadataRegistry.GetFunctionByName(name.ToUpper());
			int num = args.Length;
			if (functionByName == null)
			{
				if (namePtg == null)
				{
					throw new InvalidOperationException("NamePtg must be supplied for external Functions");
				}
				ParseNode[] array = new ParseNode[num + 1];
				array[0] = new ParseNode(namePtg);
				Array.Copy(args, 0, array, 1, num);
				return new ParseNode(FuncVarPtg.Create(name, (int)((byte)(num + 1))), array);
			}
			else
			{
				if (namePtg != null)
				{
					throw new InvalidOperationException("NamePtg no applicable To internal Functions");
				}
				bool flag = !functionByName.HasFixedArgsLength;
				int index = functionByName.Index;
				if (index == 4 && args.Length == 1)
				{
					return new ParseNode(AttrPtg.GetSumSingle(), args);
				}
				this.ValidateNumArgs(args.Length, functionByName);
				AbstractFunctionPtg token;
				if (flag)
				{
					token = FuncVarPtg.Create(name, (int)((byte)num));
				}
				else
				{
					token = FuncPtg.Create(index);
				}
				return new ParseNode(token, args);
			}
		}

		// Token: 0x060027E0 RID: 10208 RVA: 0x00081048 File Offset: 0x0007F248
		private void ValidateNumArgs(int numArgs, FunctionMetadata fm)
		{
			if (numArgs < fm.MinParams)
			{
				string text = "Too few arguments to function '" + fm.Name + "'. ";
				if (fm.HasFixedArgsLength)
				{
					text = text + "Expected " + fm.MinParams;
				}
				else
				{
					object obj = text;
					text = string.Concat(new object[]
					{
						obj,
						"At least ",
						fm.MinParams,
						" were expected"
					});
				}
				object obj2 = text;
				text = string.Concat(new object[]
				{
					obj2,
					" but got ",
					numArgs,
					"."
				});
				throw new FormulaParseException(text);
			}
			int num;
			if (fm.HasUnlimitedVarags)
			{
				if (this._book != null)
				{
					num = this._book.GetSpreadsheetVersion().MaxFunctionArgs;
				}
				else
				{
					num = fm.MaxParams;
				}
			}
			else
			{
				num = fm.MaxParams;
			}
			if (numArgs > num)
			{
				string text2 = "Too many arguments to function '" + fm.Name + "'. ";
				if (fm.HasFixedArgsLength)
				{
					text2 = text2 + "Expected " + fm.MaxParams;
				}
				else
				{
					object obj3 = text2;
					text2 = string.Concat(new object[]
					{
						obj3,
						"At most ",
						fm.MaxParams,
						" were expected"
					});
				}
				object obj4 = text2;
				text2 = string.Concat(new object[]
				{
					obj4,
					" but got ",
					numArgs,
					"."
				});
				throw new FormulaParseException(text2);
			}
		}

		// Token: 0x060027E1 RID: 10209 RVA: 0x000811F3 File Offset: 0x0007F3F3
		private static bool IsArgumentDelimiter(char ch)
		{
			return ch == ',' || ch == ')';
		}

		// Token: 0x060027E2 RID: 10210 RVA: 0x00081204 File Offset: 0x0007F404
		private ParseNode[] Arguments()
		{
			ArrayList arrayList = new ArrayList(2);
			this.SkipWhite();
			if (this.look == ')')
			{
				return ParseNode.EMPTY_ARRAY;
			}
			bool flag = true;
			int num = 0;
			for (;;)
			{
				this.SkipWhite();
				if (FormulaParser.IsArgumentDelimiter(this.look))
				{
					if (flag)
					{
						arrayList.Add(new ParseNode(MissingArgPtg.instance));
						num++;
					}
					if (this.look == ')')
					{
						goto IL_94;
					}
					this.Match(',');
					flag = true;
				}
				else
				{
					arrayList.Add(this.ComparisonExpression());
					num++;
					flag = false;
					this.SkipWhite();
					if (!FormulaParser.IsArgumentDelimiter(this.look))
					{
						break;
					}
				}
			}
			throw this.expected("',' or ')'");
			IL_94:
			return (ParseNode[])arrayList.ToArray(typeof(ParseNode));
		}

		// Token: 0x060027E3 RID: 10211 RVA: 0x000812BC File Offset: 0x0007F4BC
		private ParseNode PowerFactor()
		{
			ParseNode parseNode = this.PercentFactor();
			for (;;)
			{
				this.SkipWhite();
				if (this.look != '^')
				{
					break;
				}
				this.Match('^');
				ParseNode child = this.PercentFactor();
				parseNode = new ParseNode(PowerPtg.instance, parseNode, child);
			}
			return parseNode;
		}

		// Token: 0x060027E4 RID: 10212 RVA: 0x00081300 File Offset: 0x0007F500
		private ParseNode PercentFactor()
		{
			ParseNode parseNode = this.ParseSimpleFactor();
			for (;;)
			{
				this.SkipWhite();
				if (this.look != '%')
				{
					break;
				}
				this.Match('%');
				parseNode = new ParseNode(PercentPtg.instance, parseNode);
			}
			return parseNode;
		}

		// Token: 0x060027E5 RID: 10213 RVA: 0x0008133C File Offset: 0x0007F53C
		private ParseNode ParseSimpleFactor()
		{
			this.SkipWhite();
			char c = this.look;
			if (c <= '(')
			{
				switch (c)
				{
				case '"':
					return new ParseNode(new StringPtg(this.ParseStringLiteral()));
				case '#':
					return new ParseNode(ErrPtg.ValueOf(this.ParseErrorLiteral()));
				default:
					if (c == '(')
					{
						this.Match('(');
						ParseNode child = this.ComparisonExpression();
						this.Match(')');
						return new ParseNode(ParenthesisPtg.instance, child);
					}
					break;
				}
			}
			else
			{
				switch (c)
				{
				case '+':
					this.Match('+');
					return this.ParseUnary(true);
				case ',':
					break;
				case '-':
					this.Match('-');
					return this.ParseUnary(false);
				default:
					if (c == '{')
					{
						this.Match('{');
						ParseNode result = this.ParseArray();
						this.Match('}');
						return result;
					}
					break;
				}
			}
			if (FormulaParser.IsAlpha(this.look) || char.IsDigit(this.look) || this.look == '\'' || this.look == '[')
			{
				return this.ParseRangeExpression();
			}
			if (this.look == '.')
			{
				return new ParseNode(this.ParseNumber());
			}
			throw this.expected("cell ref or constant literal");
		}

		// Token: 0x060027E6 RID: 10214 RVA: 0x00081468 File Offset: 0x0007F668
		private ParseNode ParseUnary(bool isPlus)
		{
			bool flag = FormulaParser.IsDigit(this.look) || this.look == '.';
			ParseNode parseNode = this.PowerFactor();
			if (flag)
			{
				Ptg ptg = parseNode.GetToken();
				if (ptg is NumberPtg)
				{
					if (isPlus)
					{
						return parseNode;
					}
					ptg = new NumberPtg(-((NumberPtg)ptg).Value);
					return new ParseNode(ptg);
				}
				else if (ptg is IntPtg)
				{
					if (isPlus)
					{
						return parseNode;
					}
					int value = ((IntPtg)ptg).Value;
					ptg = new NumberPtg((double)(-(double)value));
					return new ParseNode(ptg);
				}
			}
			return new ParseNode(isPlus ? UnaryPlusPtg.instance : UnaryMinusPtg.instance, parseNode);
		}

		// Token: 0x060027E7 RID: 10215 RVA: 0x00081508 File Offset: 0x0007F708
		private ParseNode ParseArray()
		{
			List<object[]> list = new List<object[]>();
			for (;;)
			{
				object[] item = this.ParseArrayRow();
				list.Add(item);
				if (this.look == '}')
				{
					goto IL_3E;
				}
				if (this.look != ';')
				{
					break;
				}
				this.Match(';');
			}
			throw this.expected("'}' or ';'");
			IL_3E:
			int count = list.Count;
			object[][] array = new object[count][];
			array = list.ToArray();
			int nColumns = array[0].Length;
			this.CheckRowLengths(array, nColumns);
			return new ParseNode(new ArrayPtg(array));
		}

		// Token: 0x060027E8 RID: 10216 RVA: 0x00081584 File Offset: 0x0007F784
		private void CheckRowLengths(object[][] values2d, int nColumns)
		{
			for (int i = 0; i < values2d.Length; i++)
			{
				int num = values2d[i].Length;
				if (num != nColumns)
				{
					throw new FormulaParseException(string.Concat(new object[]
					{
						"Array row ",
						i,
						" Has length ",
						num,
						" but row 0 Has length ",
						nColumns
					}));
				}
			}
		}

		// Token: 0x060027E9 RID: 10217 RVA: 0x000815F0 File Offset: 0x0007F7F0
		private object[] ParseArrayRow()
		{
			ArrayList arrayList = new ArrayList();
			char c;
			for (;;)
			{
				arrayList.Add(this.ParseArrayItem());
				this.SkipWhite();
				c = this.look;
				if (c != ',')
				{
					break;
				}
				this.Match(',');
			}
			if (c != ';' && c != '}')
			{
				throw this.expected("'}' or ','");
			}
			object[] array = new object[arrayList.Count];
			return arrayList.ToArray();
		}

		// Token: 0x060027EA RID: 10218 RVA: 0x00081658 File Offset: 0x0007F858
		private object ParseArrayItem()
		{
			this.SkipWhite();
			char c = this.look;
			if (c <= 'F')
			{
				switch (c)
				{
				case '"':
					return this.ParseStringLiteral();
				case '#':
					return ErrorConstant.ValueOf(this.ParseErrorLiteral());
				default:
					if (c == '-')
					{
						this.Match('-');
						this.SkipWhite();
						return FormulaParser.ConvertArrayNumber(this.ParseNumber(), false);
					}
					if (c != 'F')
					{
						goto IL_7F;
					}
					break;
				}
			}
			else if (c != 'T' && c != 'f' && c != 't')
			{
				goto IL_7F;
			}
			return this.ParseBooleanLiteral();
			IL_7F:
			return FormulaParser.ConvertArrayNumber(this.ParseNumber(), true);
		}

		// Token: 0x060027EB RID: 10219 RVA: 0x000816F8 File Offset: 0x0007F8F8
		private bool ParseBooleanLiteral()
		{
			string value = this.ParseUnquotedIdentifier();
			if ("TRUE".Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if ("FALSE".Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			throw this.expected("'TRUE' or 'FALSE'");
		}

		// Token: 0x060027EC RID: 10220 RVA: 0x00081738 File Offset: 0x0007F938
		private static double ConvertArrayNumber(Ptg ptg, bool isPositive)
		{
			double num;
			if (ptg is IntPtg)
			{
				num = (double)((IntPtg)ptg).Value;
			}
			else
			{
				if (!(ptg is NumberPtg))
				{
					throw new Exception("Unexpected ptg (" + ptg.GetType().Name + ")");
				}
				num = ((NumberPtg)ptg).Value;
			}
			if (!isPositive)
			{
				num = -num;
			}
			return num;
		}

		// Token: 0x060027ED RID: 10221 RVA: 0x0008179C File Offset: 0x0007F99C
		private Ptg ParseNumber()
		{
			string text = null;
			string exponent = null;
			string num = this.GetNum();
			if (this.look == '.')
			{
				this.GetChar();
				text = this.GetNum();
			}
			if (this.look == 'E')
			{
				this.GetChar();
				string str = "";
				if (this.look == '+')
				{
					this.GetChar();
				}
				else if (this.look == '-')
				{
					this.GetChar();
					str = "-";
				}
				string num2 = this.GetNum();
				if (num2 == null)
				{
					throw this.expected("int");
				}
				exponent = str + num2;
			}
			if (num == null && text == null)
			{
				throw this.expected("int");
			}
			return FormulaParser.GetNumberPtgFromString(num, text, exponent);
		}

		// Token: 0x060027EE RID: 10222 RVA: 0x00081844 File Offset: 0x0007FA44
		private int ParseErrorLiteral()
		{
			this.Match('#');
			string text = this.ParseUnquotedIdentifier().ToUpper();
			char c = text[0];
			if (c <= 'N')
			{
				if (c != 'D')
				{
					if (c == 'N')
					{
						if (text.Equals("NAME"))
						{
							this.Match('?');
							return 29;
						}
						if (text.Equals("NUM"))
						{
							this.Match('!');
							return 36;
						}
						if (text.Equals("NULL"))
						{
							this.Match('!');
							return 0;
						}
						if (!text.Equals("N"))
						{
							throw this.expected("#NAME?, #NUM!, #NULL! or #N/A");
						}
						this.Match('/');
						if (this.look != 'A' && this.look != 'a')
						{
							throw this.expected("#N/A");
						}
						this.Match(this.look);
						return 42;
					}
				}
				else
				{
					if (text.Equals("DIV"))
					{
						this.Match('/');
						this.Match('0');
						this.Match('!');
						return 7;
					}
					throw this.expected("#DIV/0!");
				}
			}
			else if (c != 'R')
			{
				if (c == 'V')
				{
					if (text.Equals("VALUE"))
					{
						this.Match('!');
						return 15;
					}
					throw this.expected("#VALUE!");
				}
			}
			else
			{
				if (text.Equals("REF"))
				{
					this.Match('!');
					return 23;
				}
				throw this.expected("#REF!");
			}
			throw this.expected("#VALUE!, #REF!, #DIV/0!, #NAME?, #NUM!, #NULL! or #N/A");
		}

		// Token: 0x060027EF RID: 10223 RVA: 0x000819B0 File Offset: 0x0007FBB0
		private static Ptg GetNumberPtgFromString(string number1, string number2, string exponent)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (number2 == null)
			{
				stringBuilder.Append(number1);
				if (exponent != null)
				{
					stringBuilder.Append('E');
					stringBuilder.Append(exponent);
				}
				string text = stringBuilder.ToString();
				int num;
				try
				{
					num = int.Parse(text, CultureInfo.InvariantCulture);
				}
				catch (FormatException)
				{
					return new NumberPtg(text);
				}
				catch (OverflowException)
				{
					return new NumberPtg(text);
				}
				if (IntPtg.IsInRange(num))
				{
					return new IntPtg(num);
				}
				return new NumberPtg(text);
			}
			if (number1 != null)
			{
				stringBuilder.Append(number1);
			}
			stringBuilder.Append('.');
			stringBuilder.Append(number2);
			if (exponent != null)
			{
				stringBuilder.Append('E');
				stringBuilder.Append(exponent);
			}
			return new NumberPtg(stringBuilder.ToString());
		}

		// Token: 0x060027F0 RID: 10224 RVA: 0x00081A7C File Offset: 0x0007FC7C
		private string ParseStringLiteral()
		{
			this.Match('"');
			StringBuilder stringBuilder = new StringBuilder();
			for (;;)
			{
				if (this.look == '"')
				{
					this.GetChar();
					if (this.look != '"')
					{
						break;
					}
				}
				stringBuilder.Append(this.look);
				this.GetChar();
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060027F1 RID: 10225 RVA: 0x00081ACC File Offset: 0x0007FCCC
		private ParseNode Term()
		{
			ParseNode parseNode = this.PowerFactor();
			for (;;)
			{
				this.SkipWhite();
				char c = this.look;
				Ptg instance;
				if (c != '*')
				{
					if (c != '/')
					{
						break;
					}
					this.Match('/');
					instance = DividePtg.instance;
				}
				else
				{
					this.Match('*');
					instance = MultiplyPtg.instance;
				}
				ParseNode child = this.PowerFactor();
				parseNode = new ParseNode(instance, parseNode, child);
			}
			return parseNode;
		}

		// Token: 0x060027F2 RID: 10226 RVA: 0x00081B2C File Offset: 0x0007FD2C
		private ParseNode ComparisonExpression()
		{
			ParseNode parseNode = this.ConcatExpression();
			for (;;)
			{
				this.SkipWhite();
				switch (this.look)
				{
				case '<':
				case '=':
				case '>':
				{
					Ptg comparisonToken = this.GetComparisonToken();
					ParseNode child = this.ConcatExpression();
					parseNode = new ParseNode(comparisonToken, parseNode, child);
					continue;
				}
				}
				break;
			}
			return parseNode;
		}

		// Token: 0x060027F3 RID: 10227 RVA: 0x00081B80 File Offset: 0x0007FD80
		private Ptg GetComparisonToken()
		{
			if (this.look == '=')
			{
				this.Match(this.look);
				return EqualPtg.instance;
			}
			bool flag = this.look == '>';
			this.Match(this.look);
			if (flag)
			{
				if (this.look == '=')
				{
					this.Match('=');
					return GreaterEqualPtg.instance;
				}
				return GreaterThanPtg.instance;
			}
			else
			{
				switch (this.look)
				{
				case '=':
					this.Match('=');
					return LessEqualPtg.instance;
				case '>':
					this.Match('>');
					return NotEqualPtg.instance;
				default:
					return LessThanPtg.instance;
				}
			}
		}

		// Token: 0x060027F4 RID: 10228 RVA: 0x00081C1C File Offset: 0x0007FE1C
		private ParseNode ConcatExpression()
		{
			ParseNode parseNode = this.AdditiveExpression();
			for (;;)
			{
				this.SkipWhite();
				if (this.look != '&')
				{
					break;
				}
				this.Match('&');
				ParseNode child = this.AdditiveExpression();
				parseNode = new ParseNode(ConcatPtg.instance, parseNode, child);
			}
			return parseNode;
		}

		// Token: 0x060027F5 RID: 10229 RVA: 0x00081C60 File Offset: 0x0007FE60
		private ParseNode AdditiveExpression()
		{
			ParseNode parseNode = this.Term();
			for (;;)
			{
				this.SkipWhite();
				Ptg instance;
				switch (this.look)
				{
				case '+':
					this.Match('+');
					instance = AddPtg.instance;
					goto IL_4D;
				case '-':
					this.Match('-');
					instance = SubtractPtg.instance;
					goto IL_4D;
				}
				break;
				IL_4D:
				ParseNode child = this.Term();
				parseNode = new ParseNode(instance, parseNode, child);
			}
			return parseNode;
		}

		// Token: 0x060027F6 RID: 10230 RVA: 0x00081CCC File Offset: 0x0007FECC
		private void Parse()
		{
			this._pointer = 0;
			this.GetChar();
			this._rootNode = this.UnionExpression();
			if (this._pointer <= this.formulaLength)
			{
				string msg = string.Concat(new string[]
				{
					"Unused input [",
					this.formulaString.Substring(this._pointer - 1),
					"] after attempting To Parse the formula [",
					this.formulaString,
					"]"
				});
				throw new FormulaParseException(msg);
			}
		}

		// Token: 0x060027F7 RID: 10231 RVA: 0x00081D4C File Offset: 0x0007FF4C
		private ParseNode UnionExpression()
		{
			ParseNode parseNode = this.ComparisonExpression();
			bool flag = false;
			for (;;)
			{
				this.SkipWhite();
				char c = this.look;
				if (c != ',')
				{
					break;
				}
				this.GetChar();
				flag = true;
				ParseNode child = this.ComparisonExpression();
				parseNode = new ParseNode(UnionPtg.instance, parseNode, child);
			}
			if (flag)
			{
				return FormulaParser.AugmentWithMemPtg(parseNode);
			}
			return parseNode;
		}

		// Token: 0x060027F8 RID: 10232 RVA: 0x00081DA0 File Offset: 0x0007FFA0
		private Ptg[] GetRPNPtg(FormulaType formulaType)
		{
			OperandClassTransformer operandClassTransformer = new OperandClassTransformer(formulaType);
			operandClassTransformer.TransformFormula(this._rootNode);
			return ParseNode.ToTokenArray(this._rootNode);
		}

		// Token: 0x0400131C RID: 4892
		private const char TAB = '\t';

		// Token: 0x0400131D RID: 4893
		private const char CR = '\r';

		// Token: 0x0400131E RID: 4894
		private const char LF = '\n';

		// Token: 0x0400131F RID: 4895
		private string formulaString;

		// Token: 0x04001320 RID: 4896
		private int formulaLength;

		// Token: 0x04001321 RID: 4897
		private int _pointer;

		// Token: 0x04001322 RID: 4898
		private static SpreadsheetVersion _ssVersion;

		// Token: 0x04001323 RID: 4899
		private ParseNode _rootNode;

		// Token: 0x04001324 RID: 4900
		private char look;

		// Token: 0x04001325 RID: 4901
		private IFormulaParsingWorkbook _book;

		// Token: 0x04001326 RID: 4902
		private int _sheetIndex;

		// Token: 0x04001327 RID: 4903
		private string CELL_REF_PATTERN = "(\\$?[A-Za-z]+)?(\\$?[0-9]+)?";

		// Token: 0x02000404 RID: 1028
		private class SimpleRangePart
		{
			// Token: 0x060027F9 RID: 10233 RVA: 0x00081DCB File Offset: 0x0007FFCB
			public static FormulaParser.SimpleRangePart.PartType Get(bool hasLetters, bool hasDigits)
			{
				if (hasLetters)
				{
					if (!hasDigits)
					{
						return FormulaParser.SimpleRangePart.PartType.Column;
					}
					return FormulaParser.SimpleRangePart.PartType.Cell;
				}
				else
				{
					if (!hasDigits)
					{
						throw new ArgumentException("must have either letters or numbers");
					}
					return FormulaParser.SimpleRangePart.PartType.Row;
				}
			}

			// Token: 0x060027FA RID: 10234 RVA: 0x00081DE6 File Offset: 0x0007FFE6
			public SimpleRangePart(string rep, bool hasLetters, bool hasNumbers)
			{
				this._rep = rep;
				this._type = FormulaParser.SimpleRangePart.Get(hasLetters, hasNumbers);
			}

			// Token: 0x17000BB9 RID: 3001
			// (get) Token: 0x060027FB RID: 10235 RVA: 0x00081E02 File Offset: 0x00080002
			public bool IsCell
			{
				get
				{
					return this._type == FormulaParser.SimpleRangePart.PartType.Cell;
				}
			}

			// Token: 0x17000BBA RID: 3002
			// (get) Token: 0x060027FC RID: 10236 RVA: 0x00081E0D File Offset: 0x0008000D
			public bool IsRowOrColumn
			{
				get
				{
					return this._type != FormulaParser.SimpleRangePart.PartType.Cell;
				}
			}

			// Token: 0x17000BBB RID: 3003
			// (get) Token: 0x060027FD RID: 10237 RVA: 0x00081E1B File Offset: 0x0008001B
			public CellReference CellReference
			{
				get
				{
					if (this._type != FormulaParser.SimpleRangePart.PartType.Cell)
					{
						throw new InvalidOperationException("Not applicable to this type");
					}
					return new CellReference(this._rep);
				}
			}

			// Token: 0x17000BBC RID: 3004
			// (get) Token: 0x060027FE RID: 10238 RVA: 0x00081E3B File Offset: 0x0008003B
			public bool IsColumn
			{
				get
				{
					return this._type == FormulaParser.SimpleRangePart.PartType.Column;
				}
			}

			// Token: 0x17000BBD RID: 3005
			// (get) Token: 0x060027FF RID: 10239 RVA: 0x00081E46 File Offset: 0x00080046
			public bool IsRow
			{
				get
				{
					return this._type == FormulaParser.SimpleRangePart.PartType.Row;
				}
			}

			// Token: 0x17000BBE RID: 3006
			// (get) Token: 0x06002800 RID: 10240 RVA: 0x00081E51 File Offset: 0x00080051
			public string Rep
			{
				get
				{
					return this._rep;
				}
			}

			// Token: 0x06002801 RID: 10241 RVA: 0x00081E59 File Offset: 0x00080059
			public bool IsCompatibleForArea(FormulaParser.SimpleRangePart part2)
			{
				return this._type == part2._type;
			}

			// Token: 0x06002802 RID: 10242 RVA: 0x00081E6C File Offset: 0x0008006C
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder(64);
				stringBuilder.Append(base.GetType().Name).Append(" [");
				stringBuilder.Append(this._rep);
				stringBuilder.Append("]");
				return stringBuilder.ToString();
			}

			// Token: 0x04001328 RID: 4904
			private FormulaParser.SimpleRangePart.PartType _type;

			// Token: 0x04001329 RID: 4905
			private string _rep;

			// Token: 0x02000405 RID: 1029
			public enum PartType
			{
				// Token: 0x0400132B RID: 4907
				Cell,
				// Token: 0x0400132C RID: 4908
				Row,
				// Token: 0x0400132D RID: 4909
				Column
			}
		}
	}
}
