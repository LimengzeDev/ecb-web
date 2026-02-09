using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200018A RID: 394
	[Guid("00024443-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IPublishObjects : IEnumerable
	{
		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x06001C03 RID: 7171
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x06001C04 RID: 7172
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06001C05 RID: 7173
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001C06 RID: 7174
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PublishObject Add([In] XlSourceType SourceType, [MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Sheet, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HtmlType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DivID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Title);

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x06001C07 RID: 7175
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x06001C08 RID: 7176
		[DispId(170)]
		PublishObject Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DAE RID: 3502
		[DispId(0)]
		[IndexerName("_Default")]
		PublishObject this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001C0A RID: 7178
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06001C0B RID: 7179
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001C0C RID: 7180
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Publish();
	}
}
