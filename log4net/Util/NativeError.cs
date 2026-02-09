using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;

namespace log4net.Util
{
	// Token: 0x020000F0 RID: 240
	public sealed class NativeError
	{
		// Token: 0x06000749 RID: 1865 RVA: 0x0001CCB0 File Offset: 0x0001BCB0
		private NativeError(int number, string message)
		{
			this.m_number = number;
			this.m_message = message;
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x0001CCCC File Offset: 0x0001BCCC
		public int Number
		{
			get
			{
				return this.m_number;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600074B RID: 1867 RVA: 0x0001CCE4 File Offset: 0x0001BCE4
		public string Message
		{
			get
			{
				return this.m_message;
			}
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x0001CCFC File Offset: 0x0001BCFC
		[SecuritySafeCritical]
		public static NativeError GetLastError()
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			return new NativeError(lastWin32Error, NativeError.GetErrorMessage(lastWin32Error));
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x0001CD20 File Offset: 0x0001BD20
		public static NativeError GetError(int number)
		{
			return new NativeError(number, NativeError.GetErrorMessage(number));
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x0001CD40 File Offset: 0x0001BD40
		[SecuritySafeCritical]
		public static string GetErrorMessage(int messageId)
		{
			int num = 256;
			int num2 = 512;
			int num3 = 4096;
			string text = "";
			IntPtr intPtr = 0;
			IntPtr arguments = 0;
			if (messageId != 0)
			{
				int num4 = NativeError.FormatMessage(num | num3 | num2, ref intPtr, messageId, 0, ref text, 255, arguments);
				if (num4 > 0)
				{
					text = text.TrimEnd(new char[]
					{
						'\r',
						'\n'
					});
				}
				else
				{
					text = null;
				}
			}
			else
			{
				text = null;
			}
			return text;
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x0001CDDC File Offset: 0x0001BDDC
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "0x{0:x8}", new object[]
			{
				this.Number
			}) + ((this.Message != null) ? (": " + this.Message) : "");
		}

		// Token: 0x06000750 RID: 1872
		[DllImport("Kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern int FormatMessage(int dwFlags, ref IntPtr lpSource, int dwMessageId, int dwLanguageId, ref string lpBuffer, int nSize, IntPtr Arguments);

		// Token: 0x040002BA RID: 698
		private int m_number;

		// Token: 0x040002BB RID: 699
		private string m_message;
	}
}
