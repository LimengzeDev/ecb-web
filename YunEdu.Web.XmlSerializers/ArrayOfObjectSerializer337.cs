using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000156 RID: 342
	public sealed class ArrayOfObjectSerializer337 : XmlSerializer1
	{
		// Token: 0x06000577 RID: 1399 RVA: 0x000189C5 File Offset: 0x00016BC5
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserTransferResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x000189D7 File Offset: 0x00016BD7
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read173_GetUserTransferResponse();
		}
	}
}
