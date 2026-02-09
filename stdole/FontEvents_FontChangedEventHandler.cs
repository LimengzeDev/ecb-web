using System;
using System.Runtime.InteropServices;

namespace stdole
{
	// Token: 0x0200000E RID: 14
	// (Invoke) Token: 0x06000067 RID: 103
	[ComVisible(false)]
	public delegate void FontEvents_FontChangedEventHandler([MarshalAs(UnmanagedType.BStr)] [In] string PropertyName);
}
