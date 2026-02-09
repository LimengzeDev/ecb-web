using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001B6 RID: 438
	[Guid("00024470-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IListObjects : IEnumerable
	{
		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x06001E34 RID: 7732
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x06001E35 RID: 7733
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x06001E36 RID: 7734
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001E37 RID: 7735
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ListObject Add([In] XlListObjectSourceType SourceType = XlListObjectSourceType.xlSrcRange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LinkSource, [In] XlYesNoGuess XlListObjectHasHeaders = XlYesNoGuess.xlGuess, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x17000F21 RID: 3873
		[DispId(0)]
		[IndexerName("_Default")]
		ListObject this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001E39 RID: 7737
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x06001E3A RID: 7738
		[DispId(170)]
		ListObject Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x06001E3B RID: 7739
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
