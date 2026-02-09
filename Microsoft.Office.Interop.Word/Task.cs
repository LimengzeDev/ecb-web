using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000138 RID: 312
	[Guid("00020982-0000-0000-C000-000000000046")]
	[DefaultMember("Name")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Task
	{
		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06000D30 RID: 3376
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06000D31 RID: 3377
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06000D32 RID: 3378
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06000D33 RID: 3379
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06000D34 RID: 3380
		// (set) Token: 0x06000D35 RID: 3381
		[DispId(1)]
		int Left { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06000D36 RID: 3382
		// (set) Token: 0x06000D37 RID: 3383
		[DispId(2)]
		int Top { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06000D38 RID: 3384
		// (set) Token: 0x06000D39 RID: 3385
		[DispId(3)]
		int Width { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x06000D3A RID: 3386
		// (set) Token: 0x06000D3B RID: 3387
		[DispId(4)]
		int Height { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06000D3C RID: 3388
		// (set) Token: 0x06000D3D RID: 3389
		[DispId(5)]
		WdWindowState WindowState { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06000D3E RID: 3390
		// (set) Token: 0x06000D3F RID: 3391
		[DispId(6)]
		bool Visible { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000D40 RID: 3392
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Wait);

		// Token: 0x06000D41 RID: 3393
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close();

		// Token: 0x06000D42 RID: 3394
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Move([In] int Left, [In] int Top);

		// Token: 0x06000D43 RID: 3395
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Resize([In] int Width, [In] int Height);

		// Token: 0x06000D44 RID: 3396
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendWindowMessage([In] int Message, [In] int wParam, [In] int lParam);
	}
}
