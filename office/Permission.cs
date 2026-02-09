using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000FD RID: 253
	[TypeLibType(4288)]
	[Guid("000C0376-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Permission : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06000910 RID: 2320
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06000911 RID: 2321
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004DB RID: 1243
		[DispId(0)]
		UserPermission this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06000913 RID: 2323
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000914 RID: 2324
		// (set) Token: 0x06000915 RID: 2325
		[DispId(2)]
		bool EnableTrustedBrowser { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000916 RID: 2326
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		UserPermission Add([MarshalAs(UnmanagedType.BStr)] [In] string UserId, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Permission, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ExpirationDate);

		// Token: 0x06000917 RID: 2327
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyPolicy([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000918 RID: 2328
		[DispId(5)]
		object Parent { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000919 RID: 2329
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveAll();

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x0600091A RID: 2330
		// (set) Token: 0x0600091B RID: 2331
		[DispId(7)]
		bool Enabled { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x0600091C RID: 2332
		// (set) Token: 0x0600091D RID: 2333
		[DispId(8)]
		string RequestPermissionURL { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x0600091E RID: 2334
		[DispId(9)]
		string PolicyName { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x0600091F RID: 2335
		[DispId(10)]
		string PolicyDescription { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06000920 RID: 2336
		// (set) Token: 0x06000921 RID: 2337
		[DispId(11)]
		bool StoreLicenses { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06000922 RID: 2338
		// (set) Token: 0x06000923 RID: 2339
		[DispId(12)]
		string DocumentAuthor { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06000924 RID: 2340
		[DispId(13)]
		bool PermissionFromPolicy { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000925 RID: 2341
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
