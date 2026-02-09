using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000158 RID: 344
	[TypeLibType(4112)]
	[Guid("00024434-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IFilter
	{
		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x0600177F RID: 6015
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x06001780 RID: 6016
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x06001781 RID: 6017
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x06001782 RID: 6018
		[DispId(1618)]
		bool On { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x06001783 RID: 6019
		[DispId(796)]
		object Criteria1 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x06001784 RID: 6020
		[DispId(797)]
		XlAutoFilterOperator Operator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x06001785 RID: 6021
		[DispId(798)]
		object Criteria2 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}
