using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200020E RID: 526
	[Guid("00020897-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface Scenario
	{
		// Token: 0x1700148B RID: 5259
		// (get) Token: 0x060029A9 RID: 10665
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700148C RID: 5260
		// (get) Token: 0x060029AA RID: 10666
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700148D RID: 5261
		// (get) Token: 0x060029AB RID: 10667
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060029AC RID: 10668
		[DispId(912)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ChangeScenario([MarshalAs(UnmanagedType.Struct)] [In] object ChangingCells, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Values);

		// Token: 0x1700148E RID: 5262
		// (get) Token: 0x060029AD RID: 10669
		[DispId(911)]
		Range ChangingCells { [DispId(911)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700148F RID: 5263
		// (get) Token: 0x060029AE RID: 10670
		// (set) Token: 0x060029AF RID: 10671
		[DispId(910)]
		string Comment { [DispId(910)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(910)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060029B0 RID: 10672
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17001490 RID: 5264
		// (get) Token: 0x060029B1 RID: 10673
		// (set) Token: 0x060029B2 RID: 10674
		[DispId(268)]
		bool Hidden { [DispId(268)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(268)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001491 RID: 5265
		// (get) Token: 0x060029B3 RID: 10675
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001492 RID: 5266
		// (get) Token: 0x060029B4 RID: 10676
		// (set) Token: 0x060029B5 RID: 10677
		[DispId(269)]
		bool Locked { [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001493 RID: 5267
		// (get) Token: 0x060029B6 RID: 10678
		// (set) Token: 0x060029B7 RID: 10679
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060029B8 RID: 10680
		[DispId(496)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Show();

		// Token: 0x17001494 RID: 5268
		// (get) Token: 0x060029B9 RID: 10681
		[DispId(164)]
		object Values { [DispId(164)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}
