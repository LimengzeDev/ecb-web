using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000027 RID: 39
	public sealed class ArrayOfObjectSerializer34 : XmlSerializer1
	{
		// Token: 0x060001EA RID: 490 RVA: 0x0001580C File Offset: 0x00013A0C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdFaxSendInHeaders", "http://tempuri.org/");
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0001581E File Offset: 0x00013A1E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write22_mdFaxSendInHeaders((object[])objectToSerialize);
		}
	}
}
