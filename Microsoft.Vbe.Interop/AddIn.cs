using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000046 RID: 70
	[Guid("DA936B64-AC8B-11D1-B6E5-00A0C90F2744")]
	[TypeLibType(4160)]
	[DefaultMember("Description")]
	[ComImport]
	public interface AddIn
	{
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000159 RID: 345
		// (set) Token: 0x0600015A RID: 346
		[DispId(0)]
		[IndexerName("Description")]
		string Description { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600015B RID: 347
		[DispId(1)]
		VBE VBE { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600015C RID: 348
		[DispId(2)]
		Addins Collection { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600015D RID: 349
		[DispId(3)]
		string ProgId { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600015E RID: 350
		[DispId(4)]
		string Guid { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600015F RID: 351
		// (set) Token: 0x06000160 RID: 352
		[DispId(6)]
		bool Connect { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000161 RID: 353
		// (set) Token: 0x06000162 RID: 354
		[DispId(7)]
		object Object { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IDispatch)] [param: In] set; }
	}
}
