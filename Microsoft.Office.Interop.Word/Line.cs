using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000254 RID: 596
	[Guid("AE6CE2F5-B9D3-407D-85A8-0F10C63289A4")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Line
	{
		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06001B13 RID: 6931
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x06001B14 RID: 6932
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06001B15 RID: 6933
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06001B16 RID: 6934
		[DispId(2)]
		WdLineType LineType { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x06001B17 RID: 6935
		[DispId(3)]
		int Left { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x06001B18 RID: 6936
		[DispId(4)]
		int Top { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x06001B19 RID: 6937
		[DispId(5)]
		int Width { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x06001B1A RID: 6938
		[DispId(6)]
		int Height { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x06001B1B RID: 6939
		[DispId(7)]
		Range Range { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x06001B1C RID: 6940
		[DispId(8)]
		Rectangles Rectangles { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
