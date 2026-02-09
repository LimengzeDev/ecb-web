using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200015E RID: 350
	[Guid("000209A9-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface InlineShapes : IEnumerable
	{
		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x0600103D RID: 4157
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x0600103E RID: 4158
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x0600103F RID: 4159
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06001040 RID: 4160
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001041 RID: 4161
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170008E5 RID: 2277
		[DispId(0)]
		InlineShape this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001043 RID: 4163
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape AddPicture([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveWithDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x06001044 RID: 4164
		[DispId(24)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape AddOLEObject([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ClassType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x06001045 RID: 4165
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape AddOLEControl([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ClassType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x06001046 RID: 4166
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape New([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06001047 RID: 4167
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape AddHorizontalLine([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x06001048 RID: 4168
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape AddHorizontalLineStandard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x06001049 RID: 4169
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape AddPictureBullet([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);
	}
}
