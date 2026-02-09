using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001D1 RID: 465
	[InterfaceType(2)]
	[Guid("00024406-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface RecentFiles
	{
		// Token: 0x17001068 RID: 4200
		// (get) Token: 0x0600214D RID: 8525
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001069 RID: 4201
		// (get) Token: 0x0600214E RID: 8526
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x0600214F RID: 8527
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x06002150 RID: 8528
		// (set) Token: 0x06002151 RID: 8529
		[DispId(1423)]
		int Maximum { [DispId(1423)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1423)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700106C RID: 4204
		// (get) Token: 0x06002152 RID: 8530
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x06002153 RID: 8531
		[DispId(170)]
		RecentFile Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700106E RID: 4206
		[DispId(0)]
		[IndexerName("_Default")]
		RecentFile this[[In] int Index]
		{
			[DispId(0)]
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06002155 RID: 8533
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		RecentFile Add([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x06002156 RID: 8534
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
