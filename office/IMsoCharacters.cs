using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001C3 RID: 451
	[TypeLibType(4304)]
	[Guid("000C1731-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IMsoCharacters
	{
		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x0600105F RID: 4191
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x06001060 RID: 4192
		// (set) Token: 0x06001061 RID: 4193
		[DispId(139)]
		string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x06001062 RID: 4194
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001063 RID: 4195
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x06001064 RID: 4196
		[DispId(146)]
		ChartFont Font { [DispId(146)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001065 RID: 4197
		[DispId(252)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Insert([MarshalAs(UnmanagedType.BStr)] [In] string bstr);

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x06001066 RID: 4198
		// (set) Token: 0x06001067 RID: 4199
		[DispId(138)]
		string Text { [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x06001068 RID: 4200
		// (set) Token: 0x06001069 RID: 4201
		[DispId(1522)]
		string PhoneticCharacters { [DispId(1522)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1522)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x0600106A RID: 4202
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x0600106B RID: 4203
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
