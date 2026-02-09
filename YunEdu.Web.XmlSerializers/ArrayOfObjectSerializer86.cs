using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200005B RID: 91
	public sealed class ArrayOfObjectSerializer86 : XmlSerializer1
	{
		// Token: 0x06000286 RID: 646 RVA: 0x00016094 File Offset: 0x00014294
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetGaoDuanInHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000287 RID: 647 RVA: 0x000160A6 File Offset: 0x000142A6
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write48_GetGaoDuanInHeaders((object[])objectToSerialize);
		}
	}
}
