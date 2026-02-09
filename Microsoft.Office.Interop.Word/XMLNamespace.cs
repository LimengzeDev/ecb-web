using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000262 RID: 610
	[Guid("B140A023-4850-4DA6-BC5F-CC459C4507BC")]
	[TypeLibType(4288)]
	[ComImport]
	public interface XMLNamespace
	{
		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x06001B9E RID: 7070
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x06001B9F RID: 7071
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x06001BA0 RID: 7072
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x06001BA1 RID: 7073
		[DispId(2)]
		string URI { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x06001BA2 RID: 7074
		// (set) Token: 0x06001BA3 RID: 7075
		[DispId(3)]
		string Location { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x06001BA4 RID: 7076
		// (set) Token: 0x06001BA5 RID: 7077
		[DispId(4)]
		string Alias { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x06001BA6 RID: 7078
		[DispId(5)]
		XSLTransforms XSLTransforms { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x06001BA7 RID: 7079
		// (set) Token: 0x06001BA8 RID: 7080
		[DispId(6)]
		XSLTransform DefaultTransform { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x06001BA9 RID: 7081
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AttachToDocument([MarshalAs(UnmanagedType.Struct)] [In] ref object Document);

		// Token: 0x06001BAA RID: 7082
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
