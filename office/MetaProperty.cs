using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000103 RID: 259
	[Guid("000C038F-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Value")]
	[ComImport]
	public interface MetaProperty : _IMsoDispObj
	{
		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x0600093E RID: 2366
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x0600093F RID: 2367
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000940 RID: 2368
		// (set) Token: 0x06000941 RID: 2369
		[DispId(0)]
		[IndexerName("Value")]
		object Value { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000942 RID: 2370
		[DispId(1)]
		string Name { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000943 RID: 2371
		[DispId(2)]
		string Id { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06000944 RID: 2372
		[DispId(3)]
		bool IsReadOnly { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06000945 RID: 2373
		[DispId(4)]
		bool IsRequired { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06000946 RID: 2374
		[DispId(5)]
		MsoMetaPropertyType Type { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000947 RID: 2375
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Validate();

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06000948 RID: 2376
		[DispId(7)]
		string ValidationError { [TypeLibFunc(64)] [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06000949 RID: 2377
		[DispId(8)]
		object Parent { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
