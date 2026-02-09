using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000050 RID: 80
	[Guid("000C0306-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface CommandBarControls : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000094 RID: 148
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000095 RID: 149
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000096 RID: 150
		[DispId(1610809344)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CommandBarControl Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Id, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Parameter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Temporary);

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000097 RID: 151
		[DispId(1610809345)]
		int Count { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700005A RID: 90
		[DispId(0)]
		CommandBarControl this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000099 RID: 153
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600009A RID: 154
		[DispId(1610809348)]
		CommandBar Parent { [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
