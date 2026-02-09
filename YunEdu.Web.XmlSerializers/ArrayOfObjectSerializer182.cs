using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000BB RID: 187
	public sealed class ArrayOfObjectSerializer182 : XmlSerializer1
	{
		// Token: 0x060003A6 RID: 934 RVA: 0x00017054 File Offset: 0x00015254
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("UDPSIGNInHeaders", "http://tempuri.org/");
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00017066 File Offset: 0x00015266
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write96_UDPSIGNInHeaders((object[])objectToSerialize);
		}
	}
}
