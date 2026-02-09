using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000130 RID: 304
	public sealed class ArrayOfObjectSerializer299 : XmlSerializer1
	{
		// Token: 0x06000505 RID: 1285 RVA: 0x00018389 File Offset: 0x00016589
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAuditCountResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0001839B File Offset: 0x0001659B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read154_Item();
		}
	}
}
