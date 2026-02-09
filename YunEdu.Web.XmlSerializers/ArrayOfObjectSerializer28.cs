using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000021 RID: 33
	public sealed class ArrayOfObjectSerializer28 : XmlSerializer1
	{
		// Token: 0x060001D8 RID: 472 RVA: 0x00015710 File Offset: 0x00013910
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdAudioSend", "http://tempuri.org/");
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00015722 File Offset: 0x00013922
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write19_mdAudioSend((object[])objectToSerialize);
		}
	}
}
