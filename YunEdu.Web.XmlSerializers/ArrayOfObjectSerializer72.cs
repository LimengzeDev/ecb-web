using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200004D RID: 77
	public sealed class ArrayOfObjectSerializer72 : XmlSerializer1
	{
		// Token: 0x0600025C RID: 604 RVA: 0x00015E48 File Offset: 0x00014048
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAllInfo", "http://tempuri.org/");
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00015E5A File Offset: 0x0001405A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write41_GetAllInfo((object[])objectToSerialize);
		}
	}
}
