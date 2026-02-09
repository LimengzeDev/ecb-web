using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000A7 RID: 167
	public sealed class ArrayOfObjectSerializer162 : XmlSerializer1
	{
		// Token: 0x0600036A RID: 874 RVA: 0x00016D0C File Offset: 0x00014F0C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("ChargUpInHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00016D1E File Offset: 0x00014F1E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write86_ChargUpInHeaders((object[])objectToSerialize);
		}
	}
}
