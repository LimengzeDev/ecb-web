using System;
using System.IO;

namespace NPOI.OpenXml4Net.OPC.Internal.Marshallers
{
	// Token: 0x0200000E RID: 14
	public class DefaultMarshaller : PartMarshaller
	{
		// Token: 0x0600002E RID: 46 RVA: 0x00002D07 File Offset: 0x00000F07
		public bool Marshall(PackagePart part, Stream out1)
		{
			return part.Save(out1);
		}
	}
}
