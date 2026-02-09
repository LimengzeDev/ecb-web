using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000073 RID: 115
	[Guid("000C0360-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface AnswerWizard : _IMsoDispObj
	{
		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x060004B9 RID: 1209
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060004BA RID: 1210
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x060004BB RID: 1211
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x060004BC RID: 1212
		[DispId(1610809345)]
		AnswerWizardFiles Files { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060004BD RID: 1213
		[DispId(1610809346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearFileList();

		// Token: 0x060004BE RID: 1214
		[DispId(1610809347)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetFileList();
	}
}
