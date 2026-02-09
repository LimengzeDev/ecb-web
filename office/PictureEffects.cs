using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001F7 RID: 503
	[Guid("000C03D2-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface PictureEffects : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x06001176 RID: 4470
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x06001177 RID: 4471
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009BE RID: 2494
		[DispId(0)]
		PictureEffect this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x06001179 RID: 4473
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600117A RID: 4474
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x0600117B RID: 4475
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PictureEffect Insert([In] MsoPictureEffectType EffectType, [In] int Position = -1);

		// Token: 0x0600117C RID: 4476
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([In] int Index = -1);
	}
}
