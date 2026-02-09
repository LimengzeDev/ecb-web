using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000BF RID: 191
	public sealed class ArrayOfObjectSerializer186 : XmlSerializer1
	{
		// Token: 0x060003B2 RID: 946 RVA: 0x000170FC File Offset: 0x000152FC
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("UDPSIGNEXInHeaders", "http://tempuri.org/");
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0001710E File Offset: 0x0001530E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write98_UDPSIGNEXInHeaders((object[])objectToSerialize);
		}
	}
}
