using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000093 RID: 147
	public sealed class ArrayOfObjectSerializer142 : XmlSerializer1
	{
		// Token: 0x0600032E RID: 814 RVA: 0x000169C4 File Offset: 0x00014BC4
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SendSMSInHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600032F RID: 815 RVA: 0x000169D6 File Offset: 0x00014BD6
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write76_SendSMSInHeaders((object[])objectToSerialize);
		}
	}
}
