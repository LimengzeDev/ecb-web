using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200008B RID: 139
	[Guid("55F88892-7708-11D1-ACEB-006008961DA5")]
	[TypeLibType(4304)]
	[ComImport]
	public interface ICommandBarsEvents
	{
		// Token: 0x06000580 RID: 1408
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void OnUpdate();
	}
}
