using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200009D RID: 157
	public sealed class ArrayOfObjectSerializer152 : XmlSerializer1
	{
		// Token: 0x0600034C RID: 844 RVA: 0x00016B68 File Offset: 0x00014D68
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SendSMSEx_R", "http://tempuri.org/");
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00016B7A File Offset: 0x00014D7A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write81_SendSMSEx_R((object[])objectToSerialize);
		}
	}
}
