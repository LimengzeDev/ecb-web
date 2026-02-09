using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000124 RID: 292
	[Guid("000CDB0E-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface CustomXMLValidationError : _IMsoDispObj
	{
		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06000A14 RID: 2580
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06000A15 RID: 2581
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06000A16 RID: 2582
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06000A17 RID: 2583
		[DispId(1610809345)]
		string Name { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06000A18 RID: 2584
		[DispId(1610809346)]
		CustomXMLNode Node { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06000A19 RID: 2585
		[DispId(1610809347)]
		string Text { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06000A1A RID: 2586
		[DispId(1610809348)]
		MsoCustomXMLValidationErrorType Type { [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000A1B RID: 2587
		[DispId(1610809349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06000A1C RID: 2588
		[DispId(1610809350)]
		int ErrorCode { [DispId(1610809350)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
