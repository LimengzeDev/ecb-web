using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000149 RID: 329
	[TypeLibType(4112)]
	[Guid("00024425-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IFormatCondition
	{
		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x06001673 RID: 5747
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x06001674 RID: 5748
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x06001675 RID: 5749
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001676 RID: 5750
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Modify([In] XlFormatConditionType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Operator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula2);

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06001677 RID: 5751
		[DispId(108)]
		int Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06001678 RID: 5752
		[DispId(797)]
		int Operator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x06001679 RID: 5753
		[DispId(1579)]
		string Formula1 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x0600167A RID: 5754
		[DispId(1580)]
		string Formula2 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x0600167B RID: 5755
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x0600167C RID: 5756
		[DispId(435)]
		Borders Borders { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x0600167D RID: 5757
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600167E RID: 5758
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
