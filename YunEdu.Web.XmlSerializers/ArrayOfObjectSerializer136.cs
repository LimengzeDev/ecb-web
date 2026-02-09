using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200008D RID: 141
	public sealed class ArrayOfObjectSerializer136 : XmlSerializer1
	{
		// Token: 0x0600031C RID: 796 RVA: 0x000168C8 File Offset: 0x00014AC8
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("balance", "http://tempuri.org/");
		}

		// Token: 0x0600031D RID: 797 RVA: 0x000168DA File Offset: 0x00014ADA
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write73_balance((object[])objectToSerialize);
		}
	}
}
