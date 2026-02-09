using System;
using System.Xml;

namespace System.Data.SqlClient
{
	// Token: 0x020001ED RID: 493
	internal class XmlDataFeed : DataFeed
	{
		// Token: 0x06001E65 RID: 7781 RVA: 0x000D6104 File Offset: 0x000D5504
		internal XmlDataFeed(XmlReader source)
		{
			this._source = source;
		}

		// Token: 0x04001174 RID: 4468
		internal XmlReader _source;
	}
}
