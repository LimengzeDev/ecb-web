using System;
using System.Text;

namespace NPOI.HSSF.Util
{
	// Token: 0x0200031C RID: 796
	public class RangeAddress
	{
		// Token: 0x06001D4A RID: 7498 RVA: 0x000539D1 File Offset: 0x00051BD1
		public RangeAddress(string _url)
		{
			this.init(_url);
		}

		// Token: 0x06001D4B RID: 7499 RVA: 0x000539E0 File Offset: 0x00051BE0
		public RangeAddress(int _startCol, int _startRow, int _endCol, int _endRow)
		{
			this.init(string.Concat(new object[]
			{
				this.NumTo26Sys(_startCol),
				_startRow,
				":",
				this.NumTo26Sys(_endCol),
				_endRow
			}));
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06001D4C RID: 7500 RVA: 0x00053A38 File Offset: 0x00051C38
		public string Address
		{
			get
			{
				string text = "";
				if (this.m_sheetName != null)
				{
					text = text + this.m_sheetName + "!";
				}
				if (this.m_cellFrom != null)
				{
					text += this.m_cellFrom;
					if (this.m_cellTo != null)
					{
						text = text + ":" + this.m_cellTo;
					}
				}
				return text;
			}
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06001D4D RID: 7501 RVA: 0x00053A95 File Offset: 0x00051C95
		public string SheetName
		{
			get
			{
				return this.m_sheetName;
			}
		}

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x06001D4E RID: 7502 RVA: 0x00053AA0 File Offset: 0x00051CA0
		public string Range
		{
			get
			{
				string text = "";
				if (this.m_cellFrom != null)
				{
					text += this.m_cellFrom;
					if (this.m_cellTo != null)
					{
						text = text + ":" + this.m_cellTo;
					}
				}
				return text;
			}
		}

		// Token: 0x06001D4F RID: 7503 RVA: 0x00053AE3 File Offset: 0x00051CE3
		public bool IsCellOk(string _cell)
		{
			return _cell != null && (this.GetYPosition(_cell) != -1 && this.GetXPosition(_cell) != -1);
		}

		// Token: 0x06001D50 RID: 7504 RVA: 0x00053B01 File Offset: 0x00051D01
		public bool IsSheetNameOk()
		{
			return RangeAddress.IsSheetNameOk(this.m_sheetName);
		}

		// Token: 0x06001D51 RID: 7505 RVA: 0x00053B10 File Offset: 0x00051D10
		private static bool intern_isSheetNameOk(string _sheetName, bool _canBeWaitSpace)
		{
			foreach (char c in _sheetName)
			{
				if (!char.IsLetterOrDigit(c) && c != '_' && (!_canBeWaitSpace || c != ' '))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001D52 RID: 7506 RVA: 0x00053B50 File Offset: 0x00051D50
		public static bool IsSheetNameOk(string _sheetName)
		{
			return _sheetName == null || _sheetName.Equals("") || RangeAddress.intern_isSheetNameOk(_sheetName, true);
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06001D53 RID: 7507 RVA: 0x00053B7C File Offset: 0x00051D7C
		public string FromCell
		{
			get
			{
				return this.m_cellFrom;
			}
		}

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06001D54 RID: 7508 RVA: 0x00053B84 File Offset: 0x00051D84
		public string ToCell
		{
			get
			{
				return this.m_cellTo;
			}
		}

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06001D55 RID: 7509 RVA: 0x00053B8C File Offset: 0x00051D8C
		public int Width
		{
			get
			{
				if (this.m_cellFrom == null || this.m_cellTo == null)
				{
					return 0;
				}
				int xposition = this.GetXPosition(this.m_cellTo);
				int xposition2 = this.GetXPosition(this.m_cellFrom);
				if (xposition == -1 || xposition2 == -1)
				{
					return 0;
				}
				return xposition - xposition2 + 1;
			}
		}

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06001D56 RID: 7510 RVA: 0x00053BD4 File Offset: 0x00051DD4
		public int Height
		{
			get
			{
				if (this.m_cellFrom == null || this.m_cellTo == null)
				{
					return 0;
				}
				int yposition = this.GetYPosition(this.m_cellTo);
				int yposition2 = this.GetYPosition(this.m_cellFrom);
				if (yposition == -1 || yposition2 == -1)
				{
					return 0;
				}
				return yposition - yposition2 + 1;
			}
		}

		// Token: 0x06001D57 RID: 7511 RVA: 0x00053C1C File Offset: 0x00051E1C
		public void SetSize(int _width, int _height)
		{
			if (this.m_cellFrom == null)
			{
				this.m_cellFrom = "a1";
			}
			int xposition = this.GetXPosition(this.m_cellFrom);
			int yposition = this.GetYPosition(this.m_cellFrom);
			this.m_cellTo = this.NumTo26Sys(xposition + _width - 1);
			this.m_cellTo += (yposition + _height - 1).ToString();
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06001D58 RID: 7512 RVA: 0x00053C85 File Offset: 0x00051E85
		public bool HasSheetName
		{
			get
			{
				return this.m_sheetName != null;
			}
		}

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06001D59 RID: 7513 RVA: 0x00053C92 File Offset: 0x00051E92
		public bool HasRange
		{
			get
			{
				return this.m_cellFrom != null && this.m_cellTo != null && !this.m_cellFrom.Equals(this.m_cellTo);
			}
		}

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06001D5A RID: 7514 RVA: 0x00053CBA File Offset: 0x00051EBA
		public bool HasCell
		{
			get
			{
				return this.m_cellFrom != null;
			}
		}

		// Token: 0x06001D5B RID: 7515 RVA: 0x00053CC8 File Offset: 0x00051EC8
		private void init(string _url)
		{
			_url = this.RemoveString(_url, "$");
			_url = this.RemoveString(_url, "'");
			string[] array = this.ParseURL(_url);
			this.m_sheetName = array[0];
			this.m_cellFrom = array[1];
			this.m_cellTo = array[2];
			if (this.m_cellTo == null)
			{
				this.m_cellTo = this.m_cellFrom;
			}
			this.m_cellTo = this.RemoveString(this.m_cellTo, ".");
		}

		// Token: 0x06001D5C RID: 7516 RVA: 0x00053D40 File Offset: 0x00051F40
		private string[] ParseURL(string _url)
		{
			string[] array = new string[3];
			int num = _url.IndexOf(':');
			if (num >= 0)
			{
				string text = _url.Substring(0, num);
				string text2 = _url.Substring(num + 1);
				num = text.IndexOf('!');
				if (num >= 0)
				{
					array[0] = text.Substring(0, num);
					array[1] = text.Substring(num + 1);
				}
				else
				{
					array[1] = text;
				}
				num = text2.IndexOf('!');
				if (num >= 0)
				{
					array[2] = text2.Substring(num + 1);
				}
				else
				{
					array[2] = text2;
				}
			}
			else
			{
				num = _url.IndexOf('!');
				if (num >= 0)
				{
					array[0] = _url.Substring(0, num);
					array[1] = _url.Substring(num + 1);
				}
				else
				{
					array[1] = _url;
				}
			}
			return array;
		}

		// Token: 0x06001D5D RID: 7517 RVA: 0x00053DEC File Offset: 0x00051FEC
		public int GetYPosition(string _subrange)
		{
			int num = -1;
			_subrange = _subrange.Trim();
			if (_subrange.Length != 0)
			{
				string digitPart = this.GetDigitPart(_subrange);
				try
				{
					num = int.Parse(digitPart);
					if (num > 66666)
					{
						num = -1;
					}
				}
				catch (Exception)
				{
					num = -1;
				}
			}
			return num;
		}

		// Token: 0x06001D5E RID: 7518 RVA: 0x00053E3C File Offset: 0x0005203C
		private static bool IsLetter(string _str)
		{
			bool result = true;
			if (!_str.Equals(""))
			{
				foreach (char c in _str)
				{
					if (!char.IsLetter(c))
					{
						result = false;
						break;
					}
				}
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06001D5F RID: 7519 RVA: 0x00053E84 File Offset: 0x00052084
		public int GetXPosition(string _subrange)
		{
			int result = -1;
			string text = this.Filter(_subrange);
			text = this.GetCharPart(_subrange);
			if (RangeAddress.IsLetter(text) && (text.Length == 2 || text.Length == 1))
			{
				result = this.Get26Sys(text);
			}
			return result;
		}

		// Token: 0x06001D60 RID: 7520 RVA: 0x00053EC8 File Offset: 0x000520C8
		public string GetDigitPart(string _value)
		{
			string result = "";
			int firstDigitPosition = this.GetFirstDigitPosition(_value);
			if (firstDigitPosition >= 0)
			{
				result = _value.Substring(firstDigitPosition);
			}
			return result;
		}

		// Token: 0x06001D61 RID: 7521 RVA: 0x00053EF0 File Offset: 0x000520F0
		public string GetCharPart(string _value)
		{
			string result = "";
			int firstDigitPosition = this.GetFirstDigitPosition(_value);
			if (firstDigitPosition >= 0)
			{
				result = _value.Substring(0, firstDigitPosition);
			}
			return result;
		}

		// Token: 0x06001D62 RID: 7522 RVA: 0x00053F1C File Offset: 0x0005211C
		private string Filter(string _range)
		{
			string text = "";
			foreach (char c in _range)
			{
				if (c != '$')
				{
					text += c;
				}
			}
			return text;
		}

		// Token: 0x06001D63 RID: 7523 RVA: 0x00053F5C File Offset: 0x0005215C
		private int GetFirstDigitPosition(string _value)
		{
			int result = -1;
			if (_value != null && _value.Trim().Length == 0)
			{
				return result;
			}
			_value = _value.Trim();
			int length = _value.Length;
			for (int i = 0; i < length; i++)
			{
				if (char.IsDigit(_value[i]))
				{
					result = i;
					break;
				}
			}
			return result;
		}

		// Token: 0x06001D64 RID: 7524 RVA: 0x00053FAC File Offset: 0x000521AC
		public int Get26Sys(string _s)
		{
			int num = 0;
			int num2 = 1;
			if (_s != "")
			{
				for (int i = _s.Length - 1; i >= 0; i--)
				{
					char c = _s[i];
					int num3 = (int)(char.GetNumericValue(c) - char.GetNumericValue('A') + 1.0);
					num += num3 * num2;
					num2 *= 26;
				}
				return num;
			}
			return -1;
		}

		// Token: 0x06001D65 RID: 7525 RVA: 0x00054010 File Offset: 0x00052210
		public string NumTo26Sys(int _num)
		{
			string text = "";
			do
			{
				_num--;
				int num = _num % 26;
				int num2 = 65 + num;
				_num /= 26;
				text = (char)num2 + text;
			}
			while (_num > 0);
			return text;
		}

		// Token: 0x06001D66 RID: 7526 RVA: 0x0005404C File Offset: 0x0005224C
		public string ReplaceString(string _source, string _oldPattern, string _newPattern)
		{
			StringBuilder stringBuilder = new StringBuilder(_source);
			stringBuilder = stringBuilder.Replace(_oldPattern, _newPattern);
			return stringBuilder.ToString();
		}

		// Token: 0x06001D67 RID: 7527 RVA: 0x0005406F File Offset: 0x0005226F
		public string RemoveString(string _source, string _match)
		{
			return this.ReplaceString(_source, _match, "");
		}

		// Token: 0x04000DF7 RID: 3575
		private const int WRONG_POS = -1;

		// Token: 0x04000DF8 RID: 3576
		private const int MAX_HEIGHT = 66666;

		// Token: 0x04000DF9 RID: 3577
		private string m_sheetName;

		// Token: 0x04000DFA RID: 3578
		private string m_cellFrom;

		// Token: 0x04000DFB RID: 3579
		private string m_cellTo;
	}
}
