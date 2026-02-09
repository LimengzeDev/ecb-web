using System;
using NPOI.OpenXml4Net.OPC;

namespace NPOI
{
	// Token: 0x02000005 RID: 5
	public abstract class POIXMLFactory
	{
		// Token: 0x06000032 RID: 50
		public abstract POIXMLDocumentPart CreateDocumentPart(POIXMLDocumentPart parent, PackageRelationship rel, PackagePart part);

		// Token: 0x06000033 RID: 51
		public abstract POIXMLDocumentPart CreateDocumentPart(POIXMLRelation descriptor);
	}
}
