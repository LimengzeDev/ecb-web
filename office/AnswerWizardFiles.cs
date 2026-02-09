using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000072 RID: 114
	[Guid("000C0361-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface AnswerWizardFiles : _IMsoDispObj
	{
		// Token: 0x1700029C RID: 668
		// (get) Token: 0x060004B2 RID: 1202
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x060004B3 RID: 1203
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060004B4 RID: 1204
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700029F RID: 671
		[DispId(0)]
		string this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x060004B6 RID: 1206
		[DispId(1610809346)]
		int Count { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060004B7 RID: 1207
		[DispId(1610809347)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x060004B8 RID: 1208
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([MarshalAs(UnmanagedType.BStr)] [In] string FileName);
	}
}
