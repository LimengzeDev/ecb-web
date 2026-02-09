using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000252 RID: 594
	[DefaultMember("Name")]
	[Guid("5E9A888C-E5DC-4DCB-8308-3C91FB61E6F4")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SmartTagType
	{
		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06001B05 RID: 6917
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x06001B06 RID: 6918
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x06001B07 RID: 6919
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x06001B08 RID: 6920
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x06001B09 RID: 6921
		[DispId(1003)]
		SmartTagActions SmartTagActions { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x06001B0A RID: 6922
		[DispId(1004)]
		SmartTagRecognizers SmartTagRecognizers { [DispId(1004)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x06001B0B RID: 6923
		[DispId(1005)]
		string FriendlyName { [DispId(1005)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
