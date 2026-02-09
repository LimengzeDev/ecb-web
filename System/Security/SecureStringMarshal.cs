using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace System.Security
{
	// Token: 0x02000437 RID: 1079
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class SecureStringMarshal
	{
		// Token: 0x06002869 RID: 10345 RVA: 0x000B9A4C File Offset: 0x000B7C4C
		[SecuritySafeCritical]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static IntPtr SecureStringToCoTaskMemAnsi(SecureString s)
		{
			return Marshal.SecureStringToCoTaskMemAnsi(s);
		}

		// Token: 0x0600286A RID: 10346 RVA: 0x000B9A54 File Offset: 0x000B7C54
		[SecuritySafeCritical]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static IntPtr SecureStringToGlobalAllocAnsi(SecureString s)
		{
			return Marshal.SecureStringToGlobalAllocAnsi(s);
		}

		// Token: 0x0600286B RID: 10347 RVA: 0x000B9A5C File Offset: 0x000B7C5C
		[SecuritySafeCritical]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static IntPtr SecureStringToCoTaskMemUnicode(SecureString s)
		{
			return Marshal.SecureStringToCoTaskMemUnicode(s);
		}

		// Token: 0x0600286C RID: 10348 RVA: 0x000B9A64 File Offset: 0x000B7C64
		[SecuritySafeCritical]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static IntPtr SecureStringToGlobalAllocUnicode(SecureString s)
		{
			return Marshal.SecureStringToGlobalAllocUnicode(s);
		}
	}
}
