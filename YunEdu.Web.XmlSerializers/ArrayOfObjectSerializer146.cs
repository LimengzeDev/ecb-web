using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000097 RID: 151
	public sealed class ArrayOfObjectSerializer146 : XmlSerializer1
	{
		// Token: 0x0600033A RID: 826 RVA: 0x00016A6C File Offset: 0x00014C6C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SendSMS_RInHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00016A7E File Offset: 0x00014C7E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write78_SendSMS_RInHeaders((object[])objectToSerialize);
		}
	}
}
