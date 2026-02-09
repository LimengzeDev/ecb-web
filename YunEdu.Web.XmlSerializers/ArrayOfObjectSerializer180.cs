using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000B9 RID: 185
	public sealed class ArrayOfObjectSerializer180 : XmlSerializer1
	{
		// Token: 0x060003A0 RID: 928 RVA: 0x00017000 File Offset: 0x00015200
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("UDPSIGN", "http://tempuri.org/");
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00017012 File Offset: 0x00015212
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write95_UDPSIGN((object[])objectToSerialize);
		}
	}
}
