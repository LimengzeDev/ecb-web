using System;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x020000EB RID: 235
	internal class AttributePSVIInfo
	{
		// Token: 0x06000FB0 RID: 4016 RVA: 0x00041A88 File Offset: 0x0003FC88
		internal AttributePSVIInfo()
		{
			this.attributeSchemaInfo = new XmlSchemaInfo();
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x00041A9B File Offset: 0x0003FC9B
		internal void Reset()
		{
			this.typedAttributeValue = null;
			this.localName = string.Empty;
			this.namespaceUri = string.Empty;
			this.attributeSchemaInfo.Clear();
		}

		// Token: 0x0400046F RID: 1135
		internal string localName;

		// Token: 0x04000470 RID: 1136
		internal string namespaceUri;

		// Token: 0x04000471 RID: 1137
		internal object typedAttributeValue;

		// Token: 0x04000472 RID: 1138
		internal XmlSchemaInfo attributeSchemaInfo;
	}
}
