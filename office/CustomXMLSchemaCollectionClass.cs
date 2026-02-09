using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000120 RID: 288
	[Guid("000CDB0D-0000-0000-C000-000000000046")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class CustomXMLSchemaCollectionClass : _CustomXMLSchemaCollection, CustomXMLSchemaCollection, IEnumerable
	{
		// Token: 0x060009E3 RID: 2531
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern CustomXMLSchemaCollectionClass();

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x060009E4 RID: 2532
		[DispId(1610743808)]
		public virtual extern object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x060009E5 RID: 2533
		[DispId(1610743809)]
		public virtual extern int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x060009E6 RID: 2534
		[DispId(1610809344)]
		public virtual extern object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x060009E7 RID: 2535
		[DispId(1610809345)]
		public virtual extern int Count { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700056E RID: 1390
		[DispId(0)]
		public virtual extern CustomXMLSchema this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x060009E9 RID: 2537
		[DispId(1610809347)]
		public virtual extern string NamespaceURI { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060009EA RID: 2538
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CustomXMLSchema Add([MarshalAs(UnmanagedType.BStr)] [In] string NamespaceURI = "", [MarshalAs(UnmanagedType.BStr)] [In] string Alias = "", [MarshalAs(UnmanagedType.BStr)] [In] string FileName = "", [In] bool InstallForAllUsers = false);

		// Token: 0x060009EB RID: 2539
		[DispId(1610809349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddCollection([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLSchemaCollection SchemaCollection);

		// Token: 0x060009EC RID: 2540
		[DispId(1610809350)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Validate();

		// Token: 0x060009ED RID: 2541
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		public virtual extern IEnumerator GetEnumerator();
	}
}
