using System;
using System.IO;
using System.Text;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x0200000F RID: 15
	public class CodePageString
	{
		// Token: 0x0600005D RID: 93 RVA: 0x000032D0 File Offset: 0x000014D0
		public CodePageString(byte[] data, int startOffset)
		{
			int @int = LittleEndian.GetInt(data, startOffset);
			int num = startOffset + 4;
			this._value = LittleEndian.GetByteArray(data, num, @int);
			if (@int != 0 && this._value[@int - 1] != 0)
			{
				Console.WriteLine("CodePageString started at offset #" + num + " is not NULL-terminated");
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003328 File Offset: 0x00001528
		public CodePageString(string aString, int codepage)
		{
			this.SetJavaValue(aString, codepage);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003338 File Offset: 0x00001538
		public string GetJavaValue(int codepage)
		{
			string @string;
			if (codepage == -1)
			{
				@string = Encoding.UTF8.GetString(this._value);
			}
			else
			{
				@string = Encoding.GetEncoding(codepage).GetString(this._value);
			}
			int num = @string.IndexOf('\0');
			if (num == -1)
			{
				return @string;
			}
			int num2 = @string.Length - 1;
			return @string.Substring(0, num);
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000060 RID: 96 RVA: 0x0000338F File Offset: 0x0000158F
		public int Size
		{
			get
			{
				return 4 + this._value.Length;
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000339B File Offset: 0x0000159B
		public void SetJavaValue(string aString, int codepage)
		{
			if (codepage == -1)
			{
				this._value = Encoding.UTF8.GetBytes(aString + "\0");
				return;
			}
			this._value = Encoding.GetEncoding(codepage).GetBytes(aString + "\0");
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000033D9 File Offset: 0x000015D9
		public int Write(Stream out1)
		{
			LittleEndian.PutInt(this._value.Length, out1);
			out1.Write(this._value, 0, this._value.Length);
			return 4 + this._value.Length;
		}

		// Token: 0x04000030 RID: 48
		private byte[] _value;
	}
}
