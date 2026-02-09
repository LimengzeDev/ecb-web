using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000007 RID: 7
	[TypeLibType(4160)]
	[Guid("0002E16B-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Window
	{
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000010 RID: 16
		[DispId(1)]
		VBE VBE { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000011 RID: 17
		[DispId(2)]
		Windows Collection { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000012 RID: 18
		[DispId(99)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close();

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000013 RID: 19
		[DispId(100)]
		string Caption { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000014 RID: 20
		// (set) Token: 0x06000015 RID: 21
		[DispId(106)]
		bool Visible { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000016 RID: 22
		// (set) Token: 0x06000017 RID: 23
		[DispId(101)]
		int Left { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000018 RID: 24
		// (set) Token: 0x06000019 RID: 25
		[DispId(103)]
		int Top { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600001A RID: 26
		// (set) Token: 0x0600001B RID: 27
		[DispId(105)]
		int Width { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600001C RID: 28
		// (set) Token: 0x0600001D RID: 29
		[DispId(107)]
		int Height { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600001E RID: 30
		// (set) Token: 0x0600001F RID: 31
		[DispId(109)]
		vbext_WindowState WindowState { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000020 RID: 32
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetFocus();

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000021 RID: 33
		[DispId(112)]
		vbext_WindowType Type { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000022 RID: 34
		[DispId(113)]
		[TypeLibFunc(65)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetKind([In] vbext_WindowType eKind);

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000023 RID: 35
		[DispId(116)]
		LinkedWindows LinkedWindows { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000024 RID: 36
		[DispId(117)]
		Window LinkedWindowFrame { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000025 RID: 37
		[DispId(118)]
		[TypeLibFunc(65)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Detach();

		// Token: 0x06000026 RID: 38
		[TypeLibFunc(65)]
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Attach([In] int lWindowHandle);

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000027 RID: 39
		[DispId(120)]
		int HWnd { [DispId(120)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
