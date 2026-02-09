using System;
using System.IO;
using NPOI.OpenXml4Net.OPC.Internal.Unmarshallers;

namespace NPOI.OpenXml4Net.OPC.Internal
{
	// Token: 0x02000018 RID: 24
	public interface PartUnmarshaller
	{
		// Token: 0x060000EB RID: 235
		PackagePart Unmarshall(UnmarshallContext context, Stream in1);
	}
}
