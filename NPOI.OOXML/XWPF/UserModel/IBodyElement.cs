using System;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000AA RID: 170
	public interface IBodyElement
	{
		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600093A RID: 2362
		IBody Body { get; }

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600093B RID: 2363
		POIXMLDocumentPart Part { get; }

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600093C RID: 2364
		BodyType PartType { get; }

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600093D RID: 2365
		BodyElementType ElementType { get; }
	}
}
