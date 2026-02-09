using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000B5 RID: 181
	public sealed class ArrayOfObjectSerializer176 : XmlSerializer1
	{
		// Token: 0x06000394 RID: 916 RVA: 0x00016F58 File Offset: 0x00015158
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("UDPPwd", "http://tempuri.org/");
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00016F6A File Offset: 0x0001516A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write93_UDPPwd((object[])objectToSerialize);
		}
	}
}
