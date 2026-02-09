using System;
using System.IO;

namespace NPOI.OpenXml4Net.OPC.Internal
{
	// Token: 0x0200000D RID: 13
	public interface PartMarshaller
	{
		// Token: 0x0600002D RID: 45
		bool Marshall(PackagePart part, Stream out1);
	}
}
