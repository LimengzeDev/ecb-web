using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002A6 RID: 678
	[DefaultMember("_Default")]
	[Guid("0002447D-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface ListDataFormat
	{
		// Token: 0x17001C6E RID: 7278
		// (get) Token: 0x06003854 RID: 14420
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C6F RID: 7279
		// (get) Token: 0x06003855 RID: 14421
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C70 RID: 7280
		// (get) Token: 0x06003856 RID: 14422
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001C71 RID: 7281
		// (get) Token: 0x06003857 RID: 14423
		[DispId(0)]
		[IndexerName("_Default")]
		XlListDataType _Default { [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C72 RID: 7282
		// (get) Token: 0x06003858 RID: 14424
		[DispId(2348)]
		object Choices { [DispId(2348)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001C73 RID: 7283
		// (get) Token: 0x06003859 RID: 14425
		[DispId(2349)]
		int DecimalPlaces { [DispId(2349)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C74 RID: 7284
		// (get) Token: 0x0600385A RID: 14426
		[DispId(2350)]
		object DefaultValue { [DispId(2350)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001C75 RID: 7285
		// (get) Token: 0x0600385B RID: 14427
		[DispId(2351)]
		bool IsPercent { [DispId(2351)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C76 RID: 7286
		// (get) Token: 0x0600385C RID: 14428
		[DispId(2352)]
		int lcid { [DispId(2352)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C77 RID: 7287
		// (get) Token: 0x0600385D RID: 14429
		[DispId(2353)]
		int MaxCharacters { [DispId(2353)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C78 RID: 7288
		// (get) Token: 0x0600385E RID: 14430
		[DispId(2354)]
		object MaxNumber { [DispId(2354)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001C79 RID: 7289
		// (get) Token: 0x0600385F RID: 14431
		[DispId(2355)]
		object MinNumber { [DispId(2355)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001C7A RID: 7290
		// (get) Token: 0x06003860 RID: 14432
		[DispId(2356)]
		bool Required { [DispId(2356)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C7B RID: 7291
		// (get) Token: 0x06003861 RID: 14433
		[DispId(108)]
		XlListDataType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C7C RID: 7292
		// (get) Token: 0x06003862 RID: 14434
		[DispId(296)]
		bool ReadOnly { [DispId(296)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C7D RID: 7293
		// (get) Token: 0x06003863 RID: 14435
		[DispId(2357)]
		bool AllowFillIn { [DispId(2357)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }
	}
}
