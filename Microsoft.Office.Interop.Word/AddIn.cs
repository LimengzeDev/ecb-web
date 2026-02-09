using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000134 RID: 308
	[TypeLibType(4288)]
	[Guid("0002097E-0000-0000-C000-000000000046")]
	[DefaultMember("Name")]
	[ComImport]
	public interface AddIn
	{
		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06000D09 RID: 3337
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06000D0A RID: 3338
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06000D0B RID: 3339
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06000D0C RID: 3340
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06000D0D RID: 3341
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06000D0E RID: 3342
		[DispId(3)]
		string Path { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06000D0F RID: 3343
		// (set) Token: 0x06000D10 RID: 3344
		[DispId(4)]
		bool Installed { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06000D11 RID: 3345
		[DispId(5)]
		bool Compiled { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06000D12 RID: 3346
		[DispId(6)]
		bool Autoload { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000D13 RID: 3347
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
