using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200005D RID: 93
	public sealed class ArrayOfObjectSerializer88 : XmlSerializer1
	{
		// Token: 0x0600028C RID: 652 RVA: 0x000160E8 File Offset: 0x000142E8
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mt", "http://tempuri.org/");
		}

		// Token: 0x0600028D RID: 653 RVA: 0x000160FA File Offset: 0x000142FA
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write49_mt((object[])objectToSerialize);
		}
	}
}
