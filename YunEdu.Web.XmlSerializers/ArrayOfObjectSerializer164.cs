using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000A9 RID: 169
	public sealed class ArrayOfObjectSerializer164 : XmlSerializer1
	{
		// Token: 0x06000370 RID: 880 RVA: 0x00016D60 File Offset: 0x00014F60
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetBalance", "http://tempuri.org/");
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00016D72 File Offset: 0x00014F72
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write87_GetBalance((object[])objectToSerialize);
		}
	}
}
