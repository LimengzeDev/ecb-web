using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000FE RID: 254
	public sealed class ArrayOfObjectSerializer249 : XmlSerializer1
	{
		// Token: 0x0600046F RID: 1135 RVA: 0x00017B55 File Offset: 0x00015D55
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserTransferResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00017B67 File Offset: 0x00015D67
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read129_GetUserTransferResponse();
		}
	}
}
