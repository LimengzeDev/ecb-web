using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200003B RID: 59
	public sealed class ArrayOfObjectSerializer54 : XmlSerializer1
	{
		// Token: 0x06000226 RID: 550 RVA: 0x00015B54 File Offset: 0x00013D54
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("bianliangInHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00015B66 File Offset: 0x00013D66
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write32_bianliangInHeaders((object[])objectToSerialize);
		}
	}
}
