using System;
using System.Collections.Generic;

namespace System.Xml
{
	// Token: 0x020000A5 RID: 165
	internal interface IDtdInfo
	{
		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060005BF RID: 1471
		XmlQualifiedName Name { get; }

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060005C0 RID: 1472
		string InternalDtdSubset { get; }

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060005C1 RID: 1473
		bool HasDefaultAttributes { get; }

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060005C2 RID: 1474
		bool HasNonCDataAttributes { get; }

		// Token: 0x060005C3 RID: 1475
		IDtdAttributeListInfo LookupAttributeList(string prefix, string localName);

		// Token: 0x060005C4 RID: 1476
		IEnumerable<IDtdAttributeListInfo> GetAttributeLists();

		// Token: 0x060005C5 RID: 1477
		IDtdEntityInfo LookupEntity(string name);
	}
}
