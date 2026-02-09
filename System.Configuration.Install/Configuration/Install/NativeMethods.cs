using System;
using System.Runtime.InteropServices;

namespace System.Configuration.Install
{
	// Token: 0x02000015 RID: 21
	internal static class NativeMethods
	{
		// Token: 0x06000092 RID: 146
		[DllImport("msi.dll", CharSet = CharSet.Auto, SetLastError = true)]
		public static extern int MsiCreateRecord(int cParams);

		// Token: 0x06000093 RID: 147
		[DllImport("msi.dll", CharSet = CharSet.Auto, SetLastError = true)]
		public static extern int MsiRecordSetInteger(int hRecord, int iField, int iValue);

		// Token: 0x06000094 RID: 148
		[DllImport("msi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern int MsiRecordSetStringW(int hRecord, int iField, string szValue);

		// Token: 0x06000095 RID: 149
		[DllImport("msi.dll", CharSet = CharSet.Auto, SetLastError = true)]
		public static extern int MsiProcessMessage(int hInstall, int messageType, int hRecord);

		// Token: 0x040000C4 RID: 196
		public const int INSTALLMESSAGE_ERROR = 16777216;
	}
}
