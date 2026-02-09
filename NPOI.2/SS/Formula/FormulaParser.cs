using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Constant;
using NPOI.HSSF.Record.Formula;
using NPOI.HSSF.Record.Formula.Function;
using NPOI.SS.Util;

namespace NPOI.SS.Formula
{
	// Token: 0x0200037B RID: 891
	public class FormulaParser
	{
		// Token: 0x060020ED RID: 8429 RVA: 0x0005F620 File Offset: 0x0005D820
		public FormulaParser(string formula, FormulaParsingWorkbook book, int sheetIndex)
		{
			this.formulaString = formula;
			this.pointer = 0;
			this.book = book;
			FormulaParser._ssVersion = ((book == null) ? SpreadsheetVersion.EXCEL97 : book.GetSpreadsheetVersion());
			this.formulaLength = this.formulaString.Length;
			this._sheetIndex = sheetIndex;
		}

		// Token: 0x060020EE RID: 8430 RVA: 0x0005F680 File Offset: 0x0005D880
		public static Ptg[] Parse(string formula, FormulaParsingWorkbook book)
		{
			return FormulaParser.Parse(formula, book, FormulaType.CELL);
		}

		// Token: 0x060020EF RID: 8431 RVA: 0x0005F68C File Offset: 0x0005D88C
		public static Ptg[] Parse(string formula, FormulaParsingWorkbook workbook, FormulaType formulaType, int sheetIndex)
		{
			FormulaParser formulaParser = new FormulaParser(formula, workbook, sheetIndex);
			formulaParser.Parse();
			return formulaParser.GetRPNPtg(formulaType);
		}

		// Token: 0x060020F0 RID: 8432 RVA: 0x0005F6AF File Offset: 0x0005D8AF
		public static Ptg[] Parse(string formula, FormulaParsingWorkbook workbook, FormulaType formulaType)
		{
			return FormulaParser.Parse(formula, workbook, formulaType, -1);
		}

		// Token: 0x060020F1 RID: 8433 RVA: 0x0005F6BC File Offset: 0x0005D8BC
		private void GetChar()
		{
			if (this.pointer > this.formulaLength)
			{
				throw new Exception("too far");
			}
			if (this.pointer < this.formulaLength)
			{
				this.look = this.formulaString[this.pointer];
			}
			else
			{
				this.look = '\0';
			}
			this.pointer++;
		}

		// Token: 0x060020F2 RID: 8434 RVA: 0x0005F720 File Offset: 0x0005D920
		private Exception expected(string s)
		{
			string msg;
			if (this.look == '=' && this.formulaString.Substring(0, this.pointer - 1).Trim().Length < 1)
			{
				msg = "The specified formula '" + this.formulaString + "' starts with an Equals sign which is not allowed.";
			}
			else
			{
				msg = string.Concat(new object[]
				{
					"Parse error near char ",
					this.pointer - 1,
					" '",
					this.look,
					"' in specified formula '",
					this.formulaString,
					"'. Expected ",
					s
				});
			}
			return new FormulaParser.FormulaParseException(msg);
		}

		// Token: 0x060020F3 RID: 8435 RVA: 0x0005F7CF File Offset: 0x0005D9CF
		private static bool IsAlpha(char c)
		{
			return char.IsLetter(c) || c == '$' || c == '_';
		}

		// Token: 0x060020F4 RID: 8436 RVA: 0x0005F7E5 File Offset: 0x0005D9E5
		private static bool IsDigit(char c)
		{
			return char.IsDigit(c);
		}

		// Token: 0x060020F5 RID: 8437 RVA: 0x0005F7ED File Offset: 0x0005D9ED
		private static bool IsAlNum(char c)
		{
			return FormulaParser.IsAlpha(c) || FormulaParser.IsDigit(c);
		}

		// Token: 0x060020F6 RID: 8438 RVA: 0x0005F7FF File Offset: 0x0005D9FF
		private static bool IsWhite(char c)
		{
			return c == ' ' || c == FormulaParser.TAB;
		}

		// Token: 0x060020F7 RID: 8439 RVA: 0x0005F810 File Offset: 0x0005DA10
		private void SkipWhite()
		{
			while (FormulaParser.IsWhite(this.look))
			{
				this.GetChar();
			}
		}

		// Token: 0x060020F8 RID: 8440 RVA: 0x0005F827 File Offset: 0x0005DA27
		private void Match(char x)
		{
			if (this.look != x)
			{
				throw this.expected("'" + x + "'");
			}
			this.GetChar();
		}

		// Token: 0x060020F9 RID: 8441 RVA: 0x0005F854 File Offset: 0x0005DA54
		private string ParseUnquotedIdentifier()
		{
			FormulaParser.Identifier identifier = this.ParseIdentifier();
			if (identifier.IsQuoted)
			{
				throw this.expected("unquoted identifier");
			}
			return identifier.Name;
		}

		// Token: 0x060020FA RID: 8442 RVA: 0x0005F884 File Offset: 0x0005DA84
		private FormulaParser.Identifier ParseIdentifier()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!FormulaParser.IsAlpha(this.look) && this.look != '\'' && this.look != '[')
			{
				throw this.expected("Name");
			}
			bool flag = this.look == '\'';
			if (flag)
			{
				this.Match('\'');
				bool flag2 = this.look == '\'';
				while (!flag2)
				{
					stringBuilder.Append(this.look);
					this.GetChar();
					if (this.look == '\'')
					{
						this.Match('\'');
						flag2 = (this.look != '\'');
					}
				}
			}
			else
			{
				while (FormulaParser.IsAlNum(this.look) || this.look == '.' || this.look == '[' || this.look == ']')
				{
					stringBuilder.Append(this.look);
					this.GetChar();
				}
			}
			return new FormulaParser.Identifier(stringBuilder.ToString(), flag);
		}

		// Token: 0x060020FB RID: 8443 RVA: 0x0005F96C File Offset: 0x0005DB6C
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

		// Token: 0x060020FC RID: 8444 RVA: 0x0005F9B4 File Offset: 0x0005DBB4
		private FormulaParser.SheetIdentifier ParseSheetName()
		{
			string bookName;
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
				bookName = stringBuilder.ToString();
			}
			else
			{
				bookName = null;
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
				FormulaParser.Identifier sheetIdentifier = new FormulaParser.Identifier(stringBuilder2.ToString(), true);
				this.SkipWhite();
				if (this.look == '!')
				{
					this.GetChar();
					return new FormulaParser.SheetIdentifier(bookName, sheetIdentifier);
				}
				return null;
			}
			else
			{
				if (this.look != '_' && !char.IsLetter(this.look))
				{
					return null;
				}
				StringBuilder stringBuilder3 = new StringBuilder();
				while (this.IsUnquotedSheetNameChar(this.look))
				{
					stringBuilder3.Append(this.look);
					this.GetChar();
				}
				this.SkipWhite();
				if (this.look == '!')
				{
					this.GetChar();
					return new FormulaParser.SheetIdentifier(bookName, new FormulaParser.Identifier(stringBuilder3.ToString(), false));
				}
				return null;
			}
		}

		// Token: 0x060020FD RID: 8445 RVA: 0x0005FB04 File Offset: 0x0005DD04
		private bool IsUnquotedSheetNameChar(char ch)
		{
			return char.IsLetterOrDigit(ch) || (ch == '.' || ch == '_');
		}

		// Token: 0x060020FE RID: 8446 RVA: 0x0005FB2A File Offset: 0x0005DD2A
		private void ResetPointer(int ptr)
		{
			this.pointer = ptr;
			if (this.pointer <= this.formulaLength)
			{
				this.look = this.formulaString[this.pointer - 1];
				return;
			}
			this.look = '\0';
		}

		// Token: 0x060020FF RID: 8447 RVA: 0x0005FB64 File Offset: 0x0005DD64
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

		// Token: 0x06002100 RID: 8448 RVA: 0x0005FB9C File Offset: 0x0005DD9C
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
			StringBuilder stringBuilder = new StringBuilder();
			if (!char.IsLetter(this.look))
			{
				throw this.expected("number, string, or defined name");
			}
			while (FormulaParser.IsValidDefinedNameChar(this.look))
			{
				stringBuilder.Append(this.look);
				this.GetChar();
			}
			this.SkipWhite();
			string text = stringBuilder.ToString();
			if (this.look == '(')
			{
				return this.Function(text);
			}
			if (text.Equals("TRUE", StringComparison.InvariantCultureIgnoreCase) || text.Equals("FALSE", StringComparison.InvariantCultureIgnoreCase))
			{
				return new ParseNode(new BoolPtg(text.ToUpper()));
			}
			if (this.book == null)
			{
				throw new InvalidOperationException("Need book to evaluate name '" + text + "'");
			}
			EvaluationName name = this.book.GetName(text, this._sheetIndex);
			if (name == null)
			{
				throw new FormulaParser.FormulaParseException("Specified named range '" + text + "' does not exist in the current workbook.");
			}
			if (name.IsRange)
			{
				return new ParseNode(name.CreatePtg());
			}
			throw new FormulaParser.FormulaParseException("Specified name '" + text + "' is not a range as expected.");
		}

		// Token: 0x06002101 RID: 8449 RVA: 0x0005FCE4 File Offset: 0x0005DEE4
		private ParseNode ParseRangeable()
		{
			this.SkipWhite();
			int num = this.pointer;
			FormulaParser.SheetIdentifier sheetIdentifier = this.ParseSheetName();
			if (sheetIdentifier == null)
			{
				this.ResetPointer(num);
			}
			else
			{
				this.SkipWhite();
				num = this.pointer;
			}
			FormulaParser.SimpleRangePart simpleRangePart = this.ParseSimpleRangePart();
			if (simpleRangePart == null)
			{
				if (sheetIdentifier != null)
				{
					throw new FormulaParser.FormulaParseException("Cell reference expected after sheet name at index " + this.pointer + ".");
				}
				return this.ParseNonRange(num);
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
					int ptr = this.pointer;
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
					this.ResetPointer(ptr);
					if (!simpleRangePart.IsCell)
					{
						string str;
						if (sheetIdentifier == null)
						{
							str = "";
						}
						else
						{
							str = "'" + sheetIdentifier.SheetID.Name + '!';
						}
						throw new FormulaParser.FormulaParseException(str + simpleRangePart.Rep + "' is not a proper reference.");
					}
					return this.CreateAreaRefParseNode(sheetIdentifier, simpleRangePart, simpleRangePart2);
				}
				else if (this.look == '.')
				{
					this.GetChar();
					int num2 = 1;
					while (this.look == '.')
					{
						num2++;
						this.GetChar();
					}
					bool flag2 = FormulaParser.IsWhite(this.look);
					this.SkipWhite();
					FormulaParser.SimpleRangePart simpleRangePart3 = this.ParseSimpleRangePart();
					string str2 = this.formulaString.Substring(num - 1, this.pointer - num);
					if (simpleRangePart3 == null)
					{
						if (sheetIdentifier != null)
						{
							throw new FormulaParser.FormulaParseException("Complete area reference expected after sheet name at index " + this.pointer + ".");
						}
						return this.ParseNonRange(num);
					}
					else if (flag || flag2)
					{
						if (simpleRangePart.IsRowOrColumn || simpleRangePart3.IsRowOrColumn)
						{
							throw new FormulaParser.FormulaParseException("Dotted range (full row or column) expression '" + str2 + "' must not contain whitespace.");
						}
						return this.CreateAreaRefParseNode(sheetIdentifier, simpleRangePart, simpleRangePart3);
					}
					else
					{
						if (num2 == 1 && simpleRangePart.IsRow && simpleRangePart3.IsRow)
						{
							return this.ParseNonRange(num);
						}
						if ((simpleRangePart.IsRowOrColumn || simpleRangePart3.IsRowOrColumn) && num2 != 2)
						{
							throw new FormulaParser.FormulaParseException("Dotted range (full row or column) expression '" + str2 + "' must have exactly 2 dots.");
						}
						return this.CreateAreaRefParseNode(sheetIdentifier, simpleRangePart, simpleRangePart3);
					}
				}
				else
				{
					if (simpleRangePart.IsCell && FormulaParser.IsValidCellReference(simpleRangePart.Rep))
					{
						return this.CreateAreaRefParseNode(sheetIdentifier, simpleRangePart, null);
					}
					if (sheetIdentifier != null)
					{
						throw new FormulaParser.FormulaParseException("Second part of cell reference expected after sheet name at index " + this.pointer + ".");
					}
					return this.ParseNonRange(num);
				}
			}
		}

		// Token: 0x06002102 RID: 8450 RVA: 0x0005FF78 File Offset: 0x0005E178
		private static AreaReference CreateAreaRef(FormulaParser.SimpleRangePart part1, FormulaParser.SimpleRangePart part2)
		{
			if (!part1.IsCompatibleForArea(part2))
			{
				throw new FormulaParser.FormulaParseException(string.Concat(new string[]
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
			return new AreaReference(part1.getCellReference(), part2.getCellReference());
		}

		// Token: 0x06002103 RID: 8451 RVA: 0x00060010 File Offset: 0x0005E210
		private ParseNode CreateAreaRefParseNode(FormulaParser.SheetIdentifier sheetIden, FormulaParser.SimpleRangePart part1, FormulaParser.SimpleRangePart part2)
		{
			int externIdx;
			if (sheetIden == null)
			{
				externIdx = int.MinValue;
			}
			else
			{
				string name = sheetIden.SheetID.Name;
				if (sheetIden.BookName == null)
				{
					externIdx = this.book.GetExternalSheetIndex(name);
				}
				else
				{
					externIdx = this.book.GetExternalSheetIndex(sheetIden.BookName, name);
				}
			}
			Ptg token;
			if (part2 == null)
			{
				CellReference cellReference = part1.getCellReference();
				if (sheetIden == null)
				{
					token = new RefPtg(cellReference);
				}
				else
				{
					token = new Ref3DPtg(cellReference, externIdx);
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
					token = new Area3DPtg(areaReference, externIdx);
				}
			}
			return new ParseNode(token);
		}

		// Token: 0x06002104 RID: 8452 RVA: 0x000600A4 File Offset: 0x0005E2A4
		private ParseNode ParseRangeExpression()
		{
			ParseNode parseNode = this.ParseRangeable();
			bool flag = false;
			while (this.look == ':')
			{
				int currentParsePosition = this.pointer;
				this.GetChar();
				ParseNode parseNode2 = this.ParseRangeable();
				this.CheckValidRangeOperand("LHS", currentParsePosition, parseNode);
				this.CheckValidRangeOperand("RHS", currentParsePosition, parseNode2);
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

		// Token: 0x06002105 RID: 8453 RVA: 0x00060124 File Offset: 0x0005E324
		private static bool NeedsMemFunc(ParseNode root)
		{
			Ptg token = root.GetToken();
			if (token is AbstractFunctionPtg)
			{
				return true;
			}
			if (token is ExternSheetReferenceToken)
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

		// Token: 0x06002106 RID: 8454 RVA: 0x000601B4 File Offset: 0x0005E3B4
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

		// Token: 0x06002107 RID: 8455 RVA: 0x000601EC File Offset: 0x0005E3EC
		private void CheckValidRangeOperand(string sideName, int currentParsePosition, ParseNode pn)
		{
			if (!this.IsValidRangeOperand(pn))
			{
				throw new FormulaParser.FormulaParseException(string.Concat(new object[]
				{
					"The ",
					sideName,
					" of the range operator ':' at position ",
					currentParsePosition,
					" is not a proper reference."
				}));
			}
		}

		// Token: 0x06002108 RID: 8456 RVA: 0x0006023C File Offset: 0x0005E43C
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

		// Token: 0x06002109 RID: 8457 RVA: 0x000602AC File Offset: 0x0005E4AC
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

		// Token: 0x0600210A RID: 8458 RVA: 0x0006035C File Offset: 0x0005E55C
		private int GetExternalSheetIndex(string name)
		{
			if (name[0] == '[')
			{
				int num = name.LastIndexOf(']');
				string workbookName = name.Substring(1, num - 1);
				string sheetName = name.Substring(num + 1);
				return this.book.GetExternalSheetIndex(workbookName, sheetName);
			}
			return this.book.GetExternalSheetIndex(name);
		}

		// Token: 0x0600210B RID: 8459 RVA: 0x000603AC File Offset: 0x0005E5AC
		private AreaReference ParseArea(string name)
		{
			int num = name.IndexOf('.');
			if (num < 0)
			{
				return null;
			}
			int num2 = 1;
			while (num2 < name.Length && name[num + num2] == '.')
			{
				num2++;
				if (num2 > 3)
				{
					return null;
				}
			}
			string text = name.Substring(0, num);
			if (!FormulaParser.IsValidCellReference(text))
			{
				return null;
			}
			string text2 = name.Substring(num + num2);
			if (!FormulaParser.IsValidCellReference(text2))
			{
				return null;
			}
			CellReference topLeft = new CellReference(text);
			CellReference botRight = new CellReference(text2);
			return new AreaReference(topLeft, botRight);
		}

		// Token: 0x0600210C RID: 8460 RVA: 0x0006042C File Offset: 0x0005E62C
		private static bool IsValidCellReference(string str)
		{
			return CellReference.ClassifyCellReference(str, FormulaParser._ssVersion) == NameType.CELL;
		}

		// Token: 0x0600210D RID: 8461 RVA: 0x0006043C File Offset: 0x0005E63C
		private ParseNode Function(string name)
		{
			Ptg ptg = null;
			if (!AbstractFunctionPtg.IsBuiltInFunctionName(name))
			{
				EvaluationName name2 = this.book.GetName(name, this._sheetIndex);
				if (name2 == null)
				{
					ptg = this.book.GetNameXPtg(name);
					if (ptg == null)
					{
						throw new FormulaParser.FormulaParseException("Name '" + name + "' is completely unknown in the current workbook");
					}
				}
				else
				{
					if (!name2.IsFunctionName)
					{
						throw new FormulaParser.FormulaParseException("Attempt To use name '" + name + "' as a Function, but defined name in workbook does not refer To a Function");
					}
					ptg = name2.CreatePtg();
				}
			}
			this.Match('(');
			ParseNode[] args = this.Arguments();
			this.Match(')');
			return this.GetFunction(name, ptg, args);
		}

		// Token: 0x0600210E RID: 8462 RVA: 0x000604D4 File Offset: 0x0005E6D4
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
				return new ParseNode(new FuncVarPtg(name, (byte)(num + 1)), array);
			}
			else
			{
				if (namePtg != null)
				{
					throw new InvalidOperationException("NamePtg no applicable To internal Functions");
				}
				bool flag = !functionByName.HasFixedArgsLength;
				int index = functionByName.Index;
				this.ValidateNumArgs(args.Length, functionByName);
				AbstractFunctionPtg token;
				if (flag)
				{
					token = new FuncVarPtg(name, (byte)num);
				}
				else
				{
					token = new FuncPtg(index);
				}
				return new ParseNode(token, args);
			}
		}

		// Token: 0x0600210F RID: 8463 RVA: 0x0006057C File Offset: 0x0005E77C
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
				throw new FormulaParser.FormulaParseException(text);
			}
			if (numArgs > fm.MaxParams)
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
				throw new FormulaParser.FormulaParseException(text2);
			}
		}

		// Token: 0x06002110 RID: 8464 RVA: 0x000606F3 File Offset: 0x0005E8F3
		private static bool IsArgumentDelimiter(char ch)
		{
			return ch == ',' || ch == ')';
		}

		// Token: 0x06002111 RID: 8465 RVA: 0x00060704 File Offset: 0x0005E904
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

		// Token: 0x06002112 RID: 8466 RVA: 0x000607BC File Offset: 0x0005E9BC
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

		// Token: 0x06002113 RID: 8467 RVA: 0x00060800 File Offset: 0x0005EA00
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

		// Token: 0x06002114 RID: 8468 RVA: 0x0006083C File Offset: 0x0005EA3C
		private FormulaParser.SimpleRangePart ParseSimpleRangePart()
		{
			int i = this.pointer - 1;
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
				else if (c != '$')
				{
					break;
				}
				i++;
			}
			if (i <= this.pointer - 1)
			{
				return null;
			}
			string text = this.formulaString.Substring(this.pointer - 1, i - this.pointer + 1);
			Regex regex = new Regex(this.CELL_REF_PATTERN);
			if (!regex.IsMatch(text))
			{
				return null;
			}
			if (flag2 && flag)
			{
				if (!FormulaParser.IsValidCellReference(text))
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
						num = int.Parse(text.Replace("$", ""));
					}
					catch (FormatException)
					{
						return null;
					}
					if (num < 1 || num > 65536)
					{
						return null;
					}
					goto IL_F4;
				}
				return null;
			}
			IL_F4:
			this.ResetPointer(i + 1);
			return new FormulaParser.SimpleRangePart(text, flag2, flag);
		}

		// Token: 0x06002115 RID: 8469 RVA: 0x00060964 File Offset: 0x0005EB64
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
					return new ParseNode(UnaryPlusPtg.instance, this.PowerFactor());
				case ',':
					break;
				case '-':
					this.Match('-');
					return new ParseNode(UnaryMinusPtg.instance, this.PowerFactor());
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
			return new ParseNode(this.ParseNumber());
		}

		// Token: 0x06002116 RID: 8470 RVA: 0x00060AA4 File Offset: 0x0005ECA4
		private ParseNode ParseArray()
		{
			ArrayList arrayList = new ArrayList();
			for (;;)
			{
				object[] value = this.ParseArrayRow();
				arrayList.Add(value);
				if (this.look == '}')
				{
					goto IL_3F;
				}
				if (this.look != ';')
				{
					break;
				}
				this.Match(';');
			}
			throw this.expected("'}' or ';'");
			IL_3F:
			int count = arrayList.Count;
			object[][] array = new object[count][];
			array = (object[][])arrayList.ToArray();
			int nColumns = array[0].Length;
			this.CheckRowLengths(array, nColumns);
			return new ParseNode(new ArrayPtg(array));
		}

		// Token: 0x06002117 RID: 8471 RVA: 0x00060B28 File Offset: 0x0005ED28
		private void CheckRowLengths(object[][] values2d, int nColumns)
		{
			for (int i = 0; i < values2d.Length; i++)
			{
				int num = values2d[i].Length;
				if (num != nColumns)
				{
					throw new FormulaParser.FormulaParseException(string.Concat(new object[]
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

		// Token: 0x06002118 RID: 8472 RVA: 0x00060B94 File Offset: 0x0005ED94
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

		// Token: 0x06002119 RID: 8473 RVA: 0x00060BFC File Offset: 0x0005EDFC
		private object ParseArrayItem()
		{
			this.SkipWhite();
			char c = this.look;
			if (c <= 'F')
			{
				switch (c)
				{
				case '"':
					return new UnicodeString(this.ParseStringLiteral());
				case '#':
					return ErrorConstant.ValueOf(this.ParseErrorLiteral());
				default:
					if (c != 'F')
					{
						goto IL_5F;
					}
					break;
				}
			}
			else if (c != 'T' && c != 'f' && c != 't')
			{
				goto IL_5F;
			}
			return this.ParseBooleanLiteral();
			IL_5F:
			return FormulaParser.ConvertArrayNumber(this.ParseNumber());
		}

		// Token: 0x0600211A RID: 8474 RVA: 0x00060C78 File Offset: 0x0005EE78
		private bool ParseBooleanLiteral()
		{
			string value = this.ParseUnquotedIdentifier();
			if ("TRUE".Equals(value, StringComparison.InvariantCultureIgnoreCase))
			{
				return true;
			}
			if ("FALSE".Equals(value, StringComparison.InvariantCultureIgnoreCase))
			{
				return false;
			}
			throw this.expected("'TRUE' or 'FALSE'");
		}

		// Token: 0x0600211B RID: 8475 RVA: 0x00060CB8 File Offset: 0x0005EEB8
		private static double ConvertArrayNumber(Ptg ptg)
		{
			if (ptg is IntPtg)
			{
				return (double)((IntPtg)ptg).Value;
			}
			if (ptg is NumberPtg)
			{
				return ((NumberPtg)ptg).Value;
			}
			throw new Exception("Unexpected ptg (" + ptg.GetType().Name + ")");
		}

		// Token: 0x0600211C RID: 8476 RVA: 0x00060D10 File Offset: 0x0005EF10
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

		// Token: 0x0600211D RID: 8477 RVA: 0x00060DB8 File Offset: 0x0005EFB8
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

		// Token: 0x0600211E RID: 8478 RVA: 0x00060F24 File Offset: 0x0005F124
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
					num = int.Parse(text);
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

		// Token: 0x0600211F RID: 8479 RVA: 0x00060FEC File Offset: 0x0005F1EC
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

		// Token: 0x06002120 RID: 8480 RVA: 0x0006103C File Offset: 0x0005F23C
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

		// Token: 0x06002121 RID: 8481 RVA: 0x0006109C File Offset: 0x0005F29C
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

		// Token: 0x06002122 RID: 8482 RVA: 0x000610F0 File Offset: 0x0005F2F0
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

		// Token: 0x06002123 RID: 8483 RVA: 0x0006118C File Offset: 0x0005F38C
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

		// Token: 0x06002124 RID: 8484 RVA: 0x000611D0 File Offset: 0x0005F3D0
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

		// Token: 0x06002125 RID: 8485 RVA: 0x0006123C File Offset: 0x0005F43C
		private void Parse()
		{
			this.pointer = 0;
			this.GetChar();
			this._rootNode = this.UnionExpression();
			if (this.pointer <= this.formulaLength)
			{
				string msg = string.Concat(new string[]
				{
					"Unused input [",
					this.formulaString.Substring(this.pointer - 1),
					"] after attempting To Parse the formula [",
					this.formulaString,
					"]"
				});
				throw new FormulaParser.FormulaParseException(msg);
			}
		}

		// Token: 0x06002126 RID: 8486 RVA: 0x000612BC File Offset: 0x0005F4BC
		private ParseNode UnionExpression()
		{
			ParseNode parseNode = this.ComparisonExpression();
			for (;;)
			{
				this.SkipWhite();
				char c = this.look;
				if (c != ',')
				{
					break;
				}
				this.GetChar();
				ParseNode child = this.ComparisonExpression();
				parseNode = new ParseNode(UnionPtg.instance, parseNode, child);
			}
			return parseNode;
		}

		// Token: 0x06002127 RID: 8487 RVA: 0x00061300 File Offset: 0x0005F500
		private Ptg[] GetRPNPtg(FormulaType formulaType)
		{
			OperandClassTransformer operandClassTransformer = new OperandClassTransformer(formulaType);
			operandClassTransformer.TransformFormula(this._rootNode);
			return ParseNode.ToTokenArray(this._rootNode);
		}

		// Token: 0x04000FBA RID: 4026
		private string formulaString;

		// Token: 0x04000FBB RID: 4027
		private int formulaLength;

		// Token: 0x04000FBC RID: 4028
		private int pointer;

		// Token: 0x04000FBD RID: 4029
		private static SpreadsheetVersion _ssVersion;

		// Token: 0x04000FBE RID: 4030
		private ParseNode _rootNode;

		// Token: 0x04000FBF RID: 4031
		private static char TAB = '\t';

		// Token: 0x04000FC0 RID: 4032
		private char look;

		// Token: 0x04000FC1 RID: 4033
		private FormulaParsingWorkbook book;

		// Token: 0x04000FC2 RID: 4034
		private int _sheetIndex;

		// Token: 0x04000FC3 RID: 4035
		private string CELL_REF_PATTERN = "^(\\$?[A-Za-z]+)(\\$?[0-9]+)?";

		// Token: 0x0200037C RID: 892
		private class Identifier
		{
			// Token: 0x06002129 RID: 8489 RVA: 0x00061334 File Offset: 0x0005F534
			public Identifier(string name, bool IsQuoted)
			{
				this._name = name;
				this._isQuoted = IsQuoted;
			}

			// Token: 0x17000950 RID: 2384
			// (get) Token: 0x0600212A RID: 8490 RVA: 0x0006134A File Offset: 0x0005F54A
			public string Name
			{
				get
				{
					return this._name;
				}
			}

			// Token: 0x17000951 RID: 2385
			// (get) Token: 0x0600212B RID: 8491 RVA: 0x00061352 File Offset: 0x0005F552
			public bool IsQuoted
			{
				get
				{
					return this._isQuoted;
				}
			}

			// Token: 0x0600212C RID: 8492 RVA: 0x0006135C File Offset: 0x0005F55C
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder(64);
				stringBuilder.Append(base.GetType().Name);
				stringBuilder.Append(" [");
				if (this._isQuoted)
				{
					stringBuilder.Append("'").Append(this._name).Append("'");
				}
				else
				{
					stringBuilder.Append(this._name);
				}
				stringBuilder.Append("]");
				return stringBuilder.ToString();
			}

			// Token: 0x04000FC4 RID: 4036
			private string _name;

			// Token: 0x04000FC5 RID: 4037
			private bool _isQuoted;
		}

		// Token: 0x0200037D RID: 893
		public class FormulaParseException : Exception
		{
			// Token: 0x0600212D RID: 8493 RVA: 0x000613D9 File Offset: 0x0005F5D9
			public FormulaParseException(string msg) : base(msg)
			{
			}
		}

		// Token: 0x0200037E RID: 894
		private class SheetIdentifier
		{
			// Token: 0x0600212E RID: 8494 RVA: 0x000613E2 File Offset: 0x0005F5E2
			public SheetIdentifier(string bookName, FormulaParser.Identifier sheetIdentifier)
			{
				this._bookName = bookName;
				this._sheetIdentifier = sheetIdentifier;
			}

			// Token: 0x17000952 RID: 2386
			// (get) Token: 0x0600212F RID: 8495 RVA: 0x000613F8 File Offset: 0x0005F5F8
			public string BookName
			{
				get
				{
					return this._bookName;
				}
			}

			// Token: 0x17000953 RID: 2387
			// (get) Token: 0x06002130 RID: 8496 RVA: 0x00061400 File Offset: 0x0005F600
			public FormulaParser.Identifier SheetID
			{
				get
				{
					return this._sheetIdentifier;
				}
			}

			// Token: 0x06002131 RID: 8497 RVA: 0x00061408 File Offset: 0x0005F608
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder(64);
				stringBuilder.Append(base.GetType().Name);
				stringBuilder.Append(" [");
				if (this._bookName != null)
				{
					stringBuilder.Append(" [").Append(this._sheetIdentifier.Name).Append("]");
				}
				if (this._sheetIdentifier.IsQuoted)
				{
					stringBuilder.Append("'").Append(this._sheetIdentifier.Name).Append("'");
				}
				else
				{
					stringBuilder.Append(this._sheetIdentifier.Name);
				}
				stringBuilder.Append("]");
				return stringBuilder.ToString();
			}

			// Token: 0x04000FC6 RID: 4038
			private string _bookName;

			// Token: 0x04000FC7 RID: 4039
			private FormulaParser.Identifier _sheetIdentifier;
		}

		// Token: 0x0200037F RID: 895
		private class SimpleRangePart
		{
			// Token: 0x06002132 RID: 8498 RVA: 0x000614C2 File Offset: 0x0005F6C2
			public static FormulaParser.SimpleRangePart.PartType Get(bool hasLetters, bool hasDigits)
			{
				if (hasLetters)
				{
					if (!hasDigits)
					{
						return FormulaParser.SimpleRangePart.PartType.COLUMN;
					}
					return FormulaParser.SimpleRangePart.PartType.CELL;
				}
				else
				{
					if (!hasDigits)
					{
						throw new ArgumentException("must have either letters or numbers");
					}
					return FormulaParser.SimpleRangePart.PartType.ROW;
				}
			}

			// Token: 0x06002133 RID: 8499 RVA: 0x000614DD File Offset: 0x0005F6DD
			public SimpleRangePart(string rep, bool hasLetters, bool hasNumbers)
			{
				this._rep = rep;
				this._type = FormulaParser.SimpleRangePart.Get(hasLetters, hasNumbers);
			}

			// Token: 0x17000954 RID: 2388
			// (get) Token: 0x06002134 RID: 8500 RVA: 0x000614F9 File Offset: 0x0005F6F9
			public bool IsCell
			{
				get
				{
					return this._type == FormulaParser.SimpleRangePart.PartType.CELL;
				}
			}

			// Token: 0x17000955 RID: 2389
			// (get) Token: 0x06002135 RID: 8501 RVA: 0x00061504 File Offset: 0x0005F704
			public bool IsRowOrColumn
			{
				get
				{
					return this._type != FormulaParser.SimpleRangePart.PartType.CELL;
				}
			}

			// Token: 0x06002136 RID: 8502 RVA: 0x00061512 File Offset: 0x0005F712
			public CellReference getCellReference()
			{
				if (this._type != FormulaParser.SimpleRangePart.PartType.CELL)
				{
					throw new InvalidOperationException("Not applicable to this type");
				}
				return new CellReference(this._rep);
			}

			// Token: 0x17000956 RID: 2390
			// (get) Token: 0x06002137 RID: 8503 RVA: 0x00061532 File Offset: 0x0005F732
			public bool IsColumn
			{
				get
				{
					return this._type == FormulaParser.SimpleRangePart.PartType.COLUMN;
				}
			}

			// Token: 0x17000957 RID: 2391
			// (get) Token: 0x06002138 RID: 8504 RVA: 0x0006153D File Offset: 0x0005F73D
			public bool IsRow
			{
				get
				{
					return this._type == FormulaParser.SimpleRangePart.PartType.ROW;
				}
			}

			// Token: 0x17000958 RID: 2392
			// (get) Token: 0x06002139 RID: 8505 RVA: 0x00061548 File Offset: 0x0005F748
			public string Rep
			{
				get
				{
					return this._rep;
				}
			}

			// Token: 0x0600213A RID: 8506 RVA: 0x00061550 File Offset: 0x0005F750
			public bool IsCompatibleForArea(FormulaParser.SimpleRangePart part2)
			{
				return this._type == part2._type;
			}

			// Token: 0x0600213B RID: 8507 RVA: 0x00061560 File Offset: 0x0005F760
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder(64);
				stringBuilder.Append(base.GetType().Name).Append(" [");
				stringBuilder.Append(this._rep);
				stringBuilder.Append("]");
				return stringBuilder.ToString();
			}

			// Token: 0x04000FC8 RID: 4040
			private FormulaParser.SimpleRangePart.PartType _type;

			// Token: 0x04000FC9 RID: 4041
			private string _rep;

			// Token: 0x02000380 RID: 896
			public enum PartType
			{
				// Token: 0x04000FCB RID: 4043
				CELL,
				// Token: 0x04000FCC RID: 4044
				ROW,
				// Token: 0x04000FCD RID: 4045
				COLUMN
			}
		}
	}
}
