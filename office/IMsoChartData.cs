using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000199 RID: 409
	[Guid("000C172F-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface IMsoChartData
	{
		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06000BD6 RID: 3030
		[DispId(1610743808)]
		object Workbook { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000BD7 RID: 3031
		[DispId(1610743809)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06000BD8 RID: 3032
		[DispId(1610743810)]
		bool IsLinked { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000BD9 RID: 3033
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BreakLink();

		// Token: 0x06000BDA RID: 3034
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ActivateChartDataWindow();
	}
}
