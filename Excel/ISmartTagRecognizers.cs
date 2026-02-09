using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001A9 RID: 425
	[TypeLibType(4112)]
	[Guid("00024463-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ISmartTagRecognizers : IEnumerable
	{
		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x06001DC5 RID: 7621
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EDB RID: 3803
		// (get) Token: 0x06001DC6 RID: 7622
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EDC RID: 3804
		// (get) Token: 0x06001DC7 RID: 7623
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x06001DC8 RID: 7624
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x06001DC9 RID: 7625
		[DispId(170)]
		SmartTagRecognizer Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EDF RID: 3807
		[DispId(0)]
		[IndexerName("_Default")]
		SmartTagRecognizer this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001DCB RID: 7627
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x06001DCC RID: 7628
		// (set) Token: 0x06001DCD RID: 7629
		[DispId(2217)]
		bool Recognize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
