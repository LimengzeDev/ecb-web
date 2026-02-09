using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000023 RID: 35
	public sealed class ArrayOfObjectSerializer30 : XmlSerializer1
	{
		// Token: 0x060001DE RID: 478 RVA: 0x00015764 File Offset: 0x00013964
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdAudioSendInHeaders", "http://tempuri.org/");
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00015776 File Offset: 0x00013976
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write20_mdAudioSendInHeaders((object[])objectToSerialize);
		}
	}
}
