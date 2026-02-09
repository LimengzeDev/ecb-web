using System;
using System.Globalization;
using System.Text;

namespace NPOI.HSSF.Util
{
	// Token: 0x020003C0 RID: 960
	public class RangeAddress
	{
		// Token: 0x06002662 RID: 9826 RVA: 0x0007A9CE File Offset: 0x00078BCE
		public RangeAddress(string _url)
		{
			this.init(_url);
		}

		// Token: 0x06002663 RID: 9827 RVA: 0x0007A9E0 File Offset: 0x00078BE0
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

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06002664 RID: 9828 RVA: 0x0007AA38 File Offset: 0x00078C38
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

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x06002665 RID: 9829 RVA: 0x0007AA95 File Offset: 0x00078C95
		public string SheetName
		{
			get
			{
				return this.m_sheetName;
			}
		}

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x06002666 RID: 9830 RVA: 0x0007AAA0 File Offset: 0x00078CA0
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

		// Token: 0x06002667 RID: 9831 RVA: 0x0007AAE3 File Offset: 0x00078CE3
		public bool IsCellOk(string _cell)
		{
			return _cell != null && (this.GetYPosition(_cell) != -1 && this.GetXPosition(_cell) != -1);
		}

		// Token: 0x06002668 RID: 9832 RVA: 0x0007AB01 File Offset: 0x00078D01
		public bool IsSheetNameOk()
		{
			return RangeAddress.IsSheetNameOk(this.m_sheetName);
		}

		// Token: 0x06002669 RID: 9833 RVA: 0x0007AB10 File Offset: 0x00078D10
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

		// Token: 0x0600266A RID: 9834 RVA: 0x0007AB50 File Offset: 0x00078D50
		public static bool IsSheetNameOk(string _sheetName)
		{
			return string.IsNullOrEmpty(_sheetName) || RangeAddress.intern_isSheetNameOk(_sheetName, true);
		}

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x0600266B RID: 9835 RVA: 0x0007AB74 File Offset: 0x00078D74
		public string FromCell
		{
			get
			{
				return this.m_cellFrom;
			}
		}

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x0600266C RID: 9836 RVA: 0x0007AB7C File Offset: 0x00078D7C
		public string ToCell
		{
			get
			{
				return this.m_cellTo;
			}
		}

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x0600266D RID: 9837 RVA: 0x0007AB84 File Offset: 0x00078D84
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

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x0600266E RID: 9838 RVA: 0x0007ABCC File Offset: 0x00078DCC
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

		// Token: 0x0600266F RID: 9839 RVA: 0x0007AC14 File Offset: 0x00078E14
		public void SetSize(int _width, int _height)
		{
			if (this.m_cellFrom == null)
			{
				this.m_cellFrom = "a1";
			}
			int xposition = this.GetXPosition(this.m_cellFrom);
			int yposition = this.GetYPosition(this.m_cellFrom);
			this.m_cellTo = this.NumTo26Sys(xposition + _width - 1);
			this.m_cellTo += (yposition + _height - 1).ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x06002670 RID: 9840 RVA: 0x0007AC82 File Offset: 0x00078E82
		public bool HasSheetName
		{
			get
			{
				return this.m_sheetName != null;
			}
		}

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x06002671 RID: 9841 RVA: 0x0007AC8F File Offset: 0x00078E8F
		public bool HasRange
		{
			get
			{
				return this.m_cellFrom != null && this.m_cellTo != null && !this.m_cellFrom.Equals(this.m_cellTo);
			}
		}

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x06002672 RID: 9842 RVA: 0x0007ACB7 File Offset: 0x00078EB7
		public bool HasCell
		{
			get
			{
				return this.m_cellFrom != null;
			}
		}

		// Token: 0x06002673 RID: 9843 RVA: 0x0007ACC4 File Offset: 0x00078EC4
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

		// Token: 0x06002674 RID: 9844 RVA: 0x0007AD3C File Offset: 0x00078F3C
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

		// Token: 0x06002675 RID: 9845 RVA: 0x0007ADE8 File Offset: 0x00078FE8
		public int GetYPosition(string _subrange)
		{
			int num = -1;
			_subrange = _subrange.Trim();
			if (_subrange.Length != 0)
			{
				string digitPart = this.GetDigitPart(_subrange);
				try
				{
					num = int.Parse(digitPart, CultureInfo.InvariantCulture);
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

		// Token: 0x06002676 RID: 9846 RVA: 0x0007AE40 File Offset: 0x00079040
		private static bool IsLetter(string _str)
		{
			bool result = true;
			if (!string.IsNullOrEmpty(_str))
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

		// Token: 0x06002677 RID: 9847 RVA: 0x0007AE84 File Offset: 0x00079084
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

		// Token: 0x06002678 RID: 9848 RVA: 0x0007AEC8 File Offset: 0x000790C8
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

		// Token: 0x06002679 RID: 9849 RVA: 0x0007AEF0 File Offset: 0x000790F0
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

		// Token: 0x0600267A RID: 9850 RVA: 0x0007AF1C File Offset: 0x0007911C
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

		// Token: 0x0600267B RID: 9851 RVA: 0x0007AF5C File Offset: 0x0007915C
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

		// Token: 0x0600267C RID: 9852 RVA: 0x0007AFAC File Offset: 0x000791AC
		public int Get26Sys(string _s)
		{
			int num = 0;
			int num2 = 1;
			if (!string.IsNullOrEmpty(_s))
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

		// Token: 0x0600267D RID: 9853 RVA: 0x0007B00C File Offset: 0x0007920C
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

		// Token: 0x0600267E RID: 9854 RVA: 0x0007B048 File Offset: 0x00079248
		public string ReplaceString(string _source, string _oldPattern, string _newPattern)
		{
			StringBuilder stringBuilder = new StringBuilder(_source);
			stringBuilder = stringBuilder.Replace(_oldPattern, _newPattern);
			return stringBuilder.ToString();
		}

		// Token: 0x0600267F RID: 9855 RVA: 0x0007B06B File Offset: 0x0007926B
		public string RemoveString(string _source, string _match)
		{
			return this.ReplaceString(_source, _match, "");
		}

		// Token: 0x0400129C RID: 4764
		private const int WRONG_POS = -1;

		// Token: 0x0400129D RID: 4765
		private const int MAX_HEIGHT = 66666;

		// Token: 0x0400129E RID: 4766
		private string m_sheetName;

		// Token: 0x0400129F RID: 4767
		private string m_cellFrom;

		// Token: 0x040012A0 RID: 4768
		private string m_cellTo;
	}
}
