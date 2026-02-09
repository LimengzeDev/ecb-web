using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200014F RID: 335
	[Guid("00020999-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("FormatName")]
	[ComImport]
	public interface FileConverter
	{
		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06000E2C RID: 3628
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06000E2D RID: 3629
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06000E2E RID: 3630
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06000E2F RID: 3631
		[DispId(0)]
		[IndexerName("FormatName")]
		string FormatName { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06000E30 RID: 3632
		[DispId(1)]
		string ClassName { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06000E31 RID: 3633
		[DispId(2)]
		int SaveFormat { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06000E32 RID: 3634
		[DispId(3)]
		int OpenFormat { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06000E33 RID: 3635
		[DispId(4)]
		bool CanSave { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06000E34 RID: 3636
		[DispId(5)]
		bool CanOpen { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06000E35 RID: 3637
		[DispId(6)]
		string Path { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06000E36 RID: 3638
		[DispId(7)]
		string Name { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06000E37 RID: 3639
		[DispId(8)]
		string Extensions { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
