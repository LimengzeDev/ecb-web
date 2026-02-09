using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000095 RID: 149
	public sealed class ArrayOfObjectSerializer144 : XmlSerializer1
	{
		// Token: 0x06000334 RID: 820 RVA: 0x00016A18 File Offset: 0x00014C18
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SendSMS_R", "http://tempuri.org/");
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00016A2A File Offset: 0x00014C2A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write77_SendSMS_R((object[])objectToSerialize);
		}
	}
}
