using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000167 RID: 359
	[TypeLibType(4288)]
	[Guid("000209B4-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Version
	{
		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x0600108C RID: 4236
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x0600108D RID: 4237
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x0600108E RID: 4238
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x0600108F RID: 4239
		[DispId(1003)]
		string SavedBy { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x06001090 RID: 4240
		[DispId(1004)]
		string Comment { [DispId(1004)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x06001091 RID: 4241
		[DispId(1005)]
		DateTime Date { [DispId(1005)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x06001092 RID: 4242
		[DispId(2)]
		int Index { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001093 RID: 4243
		[DispId(101)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenOld();

		// Token: 0x06001094 RID: 4244
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001095 RID: 4245
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document Open();
	}
}
