using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000299 RID: 665
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("00024470-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ListObjects
	{
		// Token: 0x17001C03 RID: 7171
		// (get) Token: 0x060037C1 RID: 14273
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C04 RID: 7172
		// (get) Token: 0x060037C2 RID: 14274
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C05 RID: 7173
		// (get) Token: 0x060037C3 RID: 14275
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060037C4 RID: 14276
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ListObject Add([In] XlListObjectSourceType SourceType = XlListObjectSourceType.xlSrcRange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LinkSource, [In] XlYesNoGuess XlListObjectHasHeaders = XlYesNoGuess.xlGuess, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x17001C06 RID: 7174
		[DispId(0)]
		[IndexerName("_Default")]
		ListObject this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[DispId(0)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060037C6 RID: 14278
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17001C07 RID: 7175
		// (get) Token: 0x060037C7 RID: 14279
		[DispId(170)]
		ListObject Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C08 RID: 7176
		// (get) Token: 0x060037C8 RID: 14280
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }
	}
}
