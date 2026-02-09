using System;
using System.Collections;
using System.Text;

namespace NPOI.SS.Util
{
	// Token: 0x020003DD RID: 989
	public class AreaReference
	{
		// Token: 0x060023C1 RID: 9153 RVA: 0x0006AFE0 File Offset: 0x000691E0
		public AreaReference(string reference)
		{
			if (!AreaReference.IsContiguous(reference))
			{
				throw new ArgumentException("References passed to the AreaReference must be contiguous, use generateContiguous(ref) if you have non-contiguous references");
			}
			string[] array = AreaReference.SeparateAreaRefs(reference);
			string text = array[0];
			if (array.Length == 1)
			{
				this._firstCell = new CellReference(text);
				this._lastCell = this._firstCell;
				this._isSingleCell = true;
				return;
			}
			if (array.Length != 2)
			{
				throw new ArgumentException("Bad area ref '" + reference + "'");
			}
			string text2 = array[1];
			if (!this.IsPlainColumn(text))
			{
				this._firstCell = new CellReference(text);
				this._lastCell = new CellReference(text2);
				this._isSingleCell = text.Equals(text2);
				return;
			}
			if (!this.IsPlainColumn(text2))
			{
				throw new Exception("Bad area ref '" + reference + "'");
			}
			bool pAbsCol = CellReference.IsPartAbsolute(text);
			bool pAbsCol2 = CellReference.IsPartAbsolute(text2);
			int pCol = CellReference.ConvertColStringToIndex(text);
			int pCol2 = CellReference.ConvertColStringToIndex(text2);
			this._firstCell = new CellReference(0, pCol, true, pAbsCol);
			this._lastCell = new CellReference(65535, pCol2, true, pAbsCol2);
			this._isSingleCell = false;
		}

		// Token: 0x060023C2 RID: 9154 RVA: 0x0006B0F0 File Offset: 0x000692F0
		private bool IsPlainColumn(string refPart)
		{
			for (int i = refPart.Length - 1; i >= 0; i--)
			{
				int num = (int)refPart[i];
				if ((num != 36 || i != 0) && (num < 65 || num > 90))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060023C3 RID: 9155 RVA: 0x0006B12D File Offset: 0x0006932D
		public static AreaReference GetWholeRow(string start, string end)
		{
			return new AreaReference("$A" + start + ":$IV" + end);
		}

		// Token: 0x060023C4 RID: 9156 RVA: 0x0006B145 File Offset: 0x00069345
		public static AreaReference GetWholeColumn(string start, string end)
		{
			return new AreaReference(start + "$1:" + end + "$65536");
		}

		// Token: 0x060023C5 RID: 9157 RVA: 0x0006B15D File Offset: 0x0006935D
		public AreaReference(CellReference topLeft, CellReference botRight)
		{
			this._firstCell = topLeft;
			this._lastCell = botRight;
			this._isSingleCell = false;
		}

		// Token: 0x060023C6 RID: 9158 RVA: 0x0006B17A File Offset: 0x0006937A
		public static bool IsContiguous(string reference)
		{
			return reference.IndexOf(',') == -1;
		}

		// Token: 0x060023C7 RID: 9159 RVA: 0x0006B18A File Offset: 0x0006938A
		public static bool IsWholeColumnReference(CellReference topLeft, CellReference botRight)
		{
			return topLeft.Row == 0 && topLeft.IsRowAbsolute && (botRight.Row == -1 || botRight.Row == 65535) && botRight.IsRowAbsolute;
		}

		// Token: 0x060023C8 RID: 9160 RVA: 0x0006B1BD File Offset: 0x000693BD
		public bool IsWholeColumnReference()
		{
			return AreaReference.IsWholeColumnReference(this._firstCell, this._lastCell);
		}

		// Token: 0x060023C9 RID: 9161 RVA: 0x0006B1D0 File Offset: 0x000693D0
		public static AreaReference[] GenerateContiguous(string reference)
		{
			ArrayList arrayList = new ArrayList();
			string[] array = reference.Split(new char[]
			{
				','
			});
			foreach (string reference2 in array)
			{
				arrayList.Add(new AreaReference(reference2));
			}
			return (AreaReference[])arrayList.ToArray(typeof(AreaReference));
		}

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x060023CA RID: 9162 RVA: 0x0006B23A File Offset: 0x0006943A
		public bool IsSingleCell
		{
			get
			{
				return this._isSingleCell;
			}
		}

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x060023CB RID: 9163 RVA: 0x0006B242 File Offset: 0x00069442
		public CellReference FirstCell
		{
			get
			{
				return this._firstCell;
			}
		}

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x060023CC RID: 9164 RVA: 0x0006B24A File Offset: 0x0006944A
		public CellReference LastCell
		{
			get
			{
				return this._lastCell;
			}
		}

		// Token: 0x060023CD RID: 9165 RVA: 0x0006B254 File Offset: 0x00069454
		public CellReference[] GetAllReferencedCells()
		{
			if (this._isSingleCell)
			{
				return new CellReference[]
				{
					this._firstCell
				};
			}
			int num = Math.Min(this._firstCell.Row, this._lastCell.Row);
			int num2 = Math.Max(this._firstCell.Row, this._lastCell.Row);
			int num3 = (int)Math.Min(this._firstCell.Col, this._lastCell.Col);
			int num4 = (int)Math.Max(this._firstCell.Col, this._lastCell.Col);
			string sheetName = this._firstCell.SheetName;
			ArrayList arrayList = new ArrayList();
			for (int i = num; i <= num2; i++)
			{
				for (int j = num3; j <= num4; j++)
				{
					CellReference value = new CellReference(sheetName, i, j, this._firstCell.IsRowAbsolute, this._firstCell.IsColAbsolute);
					arrayList.Add(value);
				}
			}
			return (CellReference[])arrayList.ToArray(typeof(CellReference));
		}

		// Token: 0x060023CE RID: 9166 RVA: 0x0006B368 File Offset: 0x00069568
		public string FormatAsString()
		{
			if (this.IsWholeColumnReference())
			{
				return CellReference.ConvertNumToColString((int)this._firstCell.Col) + ":" + CellReference.ConvertNumToColString((int)this._lastCell.Col);
			}
			StringBuilder stringBuilder = new StringBuilder(32);
			stringBuilder.Append(this._firstCell.FormatAsString());
			if (!this._isSingleCell)
			{
				stringBuilder.Append(':');
				if (this._lastCell.SheetName == null)
				{
					stringBuilder.Append(this._lastCell.FormatAsString());
				}
				else
				{
					this._lastCell.AppendCellReference(stringBuilder);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060023CF RID: 9167 RVA: 0x0006B408 File Offset: 0x00069608
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.FormatAsString());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x060023D0 RID: 9168 RVA: 0x0006B458 File Offset: 0x00069658
		private static string[] SeparateAreaRefs(string reference)
		{
			int length = reference.Length;
			int num = -1;
			bool flag = false;
			for (int i = 0; i < length; i++)
			{
				char c = reference[i];
				if (c != '\'')
				{
					if (c == ':' && !flag)
					{
						if (num >= 0)
						{
							throw new ArgumentException(string.Concat(new object[]
							{
								"More than one cell delimiter '",
								':',
								"' appears in area reference '",
								reference,
								"'"
							}));
						}
						num = i;
					}
				}
				else if (!flag)
				{
					flag = true;
				}
				else
				{
					if (i >= length - 1)
					{
						throw new ArgumentException(string.Concat(new object[]
						{
							"Area reference '",
							reference,
							"' ends with special name delimiter '",
							'\'',
							"'"
						}));
					}
					if (reference[i + 1] == '\'')
					{
						i++;
					}
					else
					{
						flag = false;
					}
				}
			}
			if (num < 0)
			{
				return new string[]
				{
					reference
				};
			}
			string text = reference.Substring(0, num);
			string text2 = reference.Substring(num + 1);
			if (text2.IndexOf('!') >= 0)
			{
				throw new Exception(string.Concat(new object[]
				{
					"Unexpected ",
					'!',
					" in second cell reference of '",
					reference,
					"'"
				}));
			}
			int num2 = text.LastIndexOf('!');
			if (num2 < 0)
			{
				return new string[]
				{
					text,
					text2
				};
			}
			string str = text.Substring(0, num2 + 1);
			return new string[]
			{
				text,
				str + text2
			};
		}

		// Token: 0x040010E0 RID: 4320
		private const char SHEET_NAME_DELIMITER = '!';

		// Token: 0x040010E1 RID: 4321
		private const char CELL_DELIMITER = ':';

		// Token: 0x040010E2 RID: 4322
		private const char SPECIAL_NAME_DELIMITER = '\'';

		// Token: 0x040010E3 RID: 4323
		private CellReference _firstCell;

		// Token: 0x040010E4 RID: 4324
		private CellReference _lastCell;

		// Token: 0x040010E5 RID: 4325
		private bool _isSingleCell;
	}
}
