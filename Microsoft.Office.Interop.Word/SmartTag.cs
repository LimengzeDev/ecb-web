using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000226 RID: 550
	[Guid("000209ED-0000-0000-C000-000000000046")]
	[DefaultMember("Name")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SmartTag
	{
		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06001A04 RID: 6660
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x06001A05 RID: 6661
		[DispId(2)]
		string XML { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x06001A06 RID: 6662
		[DispId(3)]
		Range Range { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x06001A07 RID: 6663
		[DispId(4)]
		string DownloadURL { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06001A08 RID: 6664
		[DispId(5)]
		CustomProperties Properties { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06001A09 RID: 6665
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06001A0A RID: 6666
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06001A0B RID: 6667
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001A0C RID: 6668
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06001A0D RID: 6669
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06001A0E RID: 6670
		[DispId(1003)]
		SmartTagActions SmartTagActions { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06001A0F RID: 6671
		[DispId(1004)]
		XMLNode XMLNode { [DispId(1004)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
