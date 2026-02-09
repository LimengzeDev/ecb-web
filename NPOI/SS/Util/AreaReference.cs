using System;
using System.Collections;
using System.Text;

namespace NPOI.SS.Util
{
	// Token: 0x0200054E RID: 1358
	public class AreaReference
	{
		// Token: 0x06002D87 RID: 11655 RVA: 0x00090D9C File Offset: 0x0008EF9C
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

		// Token: 0x06002D88 RID: 11656 RVA: 0x00090EAC File Offset: 0x0008F0AC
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

		// Token: 0x06002D89 RID: 11657 RVA: 0x00090EE9 File Offset: 0x0008F0E9
		public static AreaReference GetWholeRow(string start, string end)
		{
			return new AreaReference("$A" + start + ":$IV" + end);
		}

		// Token: 0x06002D8A RID: 11658 RVA: 0x00090F01 File Offset: 0x0008F101
		public static AreaReference GetWholeColumn(string start, string end)
		{
			return new AreaReference(start + "$1:" + end + "$65536");
		}

		// Token: 0x06002D8B RID: 11659 RVA: 0x00090F1C File Offset: 0x0008F11C
		public AreaReference(CellReference topLeft, CellReference botRight)
		{
			bool flag = topLeft.Row > botRight.Row;
			bool flag2 = topLeft.Col > botRight.Col;
			if (flag || flag2)
			{
				int row;
				bool isRowAbsolute;
				int row2;
				bool isRowAbsolute2;
				if (flag)
				{
					row = botRight.Row;
					isRowAbsolute = botRight.IsRowAbsolute;
					row2 = topLeft.Row;
					isRowAbsolute2 = topLeft.IsRowAbsolute;
				}
				else
				{
					row = topLeft.Row;
					isRowAbsolute = topLeft.IsRowAbsolute;
					row2 = botRight.Row;
					isRowAbsolute2 = botRight.IsRowAbsolute;
				}
				int col;
				bool isColAbsolute;
				int col2;
				bool isColAbsolute2;
				if (flag2)
				{
					col = (int)botRight.Col;
					isColAbsolute = botRight.IsColAbsolute;
					col2 = (int)topLeft.Col;
					isColAbsolute2 = topLeft.IsColAbsolute;
				}
				else
				{
					col = (int)topLeft.Col;
					isColAbsolute = topLeft.IsColAbsolute;
					col2 = (int)botRight.Col;
					isColAbsolute2 = botRight.IsColAbsolute;
				}
				this._firstCell = new CellReference(row, col, isRowAbsolute, isColAbsolute);
				this._lastCell = new CellReference(row2, col2, isRowAbsolute2, isColAbsolute2);
			}
			else
			{
				this._firstCell = topLeft;
				this._lastCell = botRight;
			}
			this._isSingleCell = false;
		}

		// Token: 0x06002D8C RID: 11660 RVA: 0x00091018 File Offset: 0x0008F218
		public static bool IsContiguous(string reference)
		{
			int num = reference.IndexOf('!');
			if (num != -1)
			{
				reference = reference.Substring(num);
			}
			return reference.IndexOf(',') == -1;
		}

		// Token: 0x06002D8D RID: 11661 RVA: 0x00091049 File Offset: 0x0008F249
		public static bool IsWholeColumnReference(CellReference topLeft, CellReference botRight)
		{
			return topLeft.Row == 0 && topLeft.IsRowAbsolute && (botRight.Row == -1 || botRight.Row == 65535) && botRight.IsRowAbsolute;
		}

		// Token: 0x06002D8E RID: 11662 RVA: 0x0009107C File Offset: 0x0008F27C
		public bool IsWholeColumnReference()
		{
			return AreaReference.IsWholeColumnReference(this._firstCell, this._lastCell);
		}

		// Token: 0x06002D8F RID: 11663 RVA: 0x00091090 File Offset: 0x0008F290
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

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x06002D90 RID: 11664 RVA: 0x000910FA File Offset: 0x0008F2FA
		public bool IsSingleCell
		{
			get
			{
				return this._isSingleCell;
			}
		}

		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x06002D91 RID: 11665 RVA: 0x00091102 File Offset: 0x0008F302
		public CellReference FirstCell
		{
			get
			{
				return this._firstCell;
			}
		}

		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x06002D92 RID: 11666 RVA: 0x0009110A File Offset: 0x0008F30A
		public CellReference LastCell
		{
			get
			{
				return this._lastCell;
			}
		}

		// Token: 0x06002D93 RID: 11667 RVA: 0x00091114 File Offset: 0x0008F314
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

		// Token: 0x06002D94 RID: 11668 RVA: 0x00091228 File Offset: 0x0008F428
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

		// Token: 0x06002D95 RID: 11669 RVA: 0x000912C8 File Offset: 0x0008F4C8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.FormatAsString());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06002D96 RID: 11670 RVA: 0x00091318 File Offset: 0x0008F518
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

		// Token: 0x040016E5 RID: 5861
		private const char SHEET_NAME_DELIMITER = '!';

		// Token: 0x040016E6 RID: 5862
		private const char CELL_DELIMITER = ':';

		// Token: 0x040016E7 RID: 5863
		private const char SPECIAL_NAME_DELIMITER = '\'';

		// Token: 0x040016E8 RID: 5864
		private CellReference _firstCell;

		// Token: 0x040016E9 RID: 5865
		private CellReference _lastCell;

		// Token: 0x040016EA RID: 5866
		private bool _isSingleCell;
	}
}
