using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000AB RID: 171
	[TypeLibType(4288)]
	[Guid("000C0364-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FileDialogFilter : _IMsoDispObj
	{
		// Token: 0x170003AC RID: 940
		// (get) Token: 0x060006BB RID: 1723
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x060006BC RID: 1724
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x060006BD RID: 1725
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x060006BE RID: 1726
		[DispId(1610809345)]
		string Extensions { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x060006BF RID: 1727
		[DispId(1610809346)]
		string Description { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
