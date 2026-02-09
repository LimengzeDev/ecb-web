using System;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200005D RID: 93
	internal interface IXmlDeclaration : IXmlNode
	{
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600039C RID: 924
		string Version { get; }

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600039D RID: 925
		// (set) Token: 0x0600039E RID: 926
		string Encoding { get; set; }

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600039F RID: 927
		// (set) Token: 0x060003A0 RID: 928
		string Standalone { get; set; }
	}
}
