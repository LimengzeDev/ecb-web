using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200019A RID: 410
	[Guid("00024454-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ICalculatedMembers : IEnumerable
	{
		// Token: 0x17000E5F RID: 3679
		// (get) Token: 0x06001D1F RID: 7455
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x06001D20 RID: 7456
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x06001D21 RID: 7457
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E62 RID: 3682
		// (get) Token: 0x06001D22 RID: 7458
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x06001D23 RID: 7459
		[DispId(170)]
		CalculatedMember Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E64 RID: 3684
		[DispId(0)]
		[IndexerName("_Default")]
		CalculatedMember this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001D25 RID: 7461
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06001D26 RID: 7462
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CalculatedMember Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.BStr)] [In] string Formula, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SolveOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);
	}
}
