using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200009F RID: 159
	public sealed class ArrayOfObjectSerializer154 : XmlSerializer1
	{
		// Token: 0x06000352 RID: 850 RVA: 0x00016BBC File Offset: 0x00014DBC
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SendSMSEx_RInHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00016BCE File Offset: 0x00014DCE
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write82_SendSMSEx_RInHeaders((object[])objectToSerialize);
		}
	}
}
