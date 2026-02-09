using System;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x020000B1 RID: 177
	internal interface IValidationEventHandling
	{
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000621 RID: 1569
		object EventHandler { get; }

		// Token: 0x06000622 RID: 1570
		void SendEvent(Exception exception, XmlSeverityType severity);
	}
}
