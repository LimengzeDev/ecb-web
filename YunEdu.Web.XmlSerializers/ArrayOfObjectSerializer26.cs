using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200001F RID: 31
	public sealed class ArrayOfObjectSerializer26 : XmlSerializer1
	{
		// Token: 0x060001D2 RID: 466 RVA: 0x000156BC File Offset: 0x000138BC
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdMmsSendFInHeaders", "http://tempuri.org/");
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x000156CE File Offset: 0x000138CE
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write18_mdMmsSendFInHeaders((object[])objectToSerialize);
		}
	}
}
