using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200009B RID: 155
	public sealed class ArrayOfObjectSerializer150 : XmlSerializer1
	{
		// Token: 0x06000346 RID: 838 RVA: 0x00016B14 File Offset: 0x00014D14
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SendSMSExInHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00016B26 File Offset: 0x00014D26
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write80_SendSMSExInHeaders((object[])objectToSerialize);
		}
	}
}
