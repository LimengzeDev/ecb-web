using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000073 RID: 115
	public sealed class ArrayOfObjectSerializer110 : XmlSerializer1
	{
		// Token: 0x060002CE RID: 718 RVA: 0x00016484 File Offset: 0x00014684
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdSmsSend_gInHeaders", "http://tempuri.org/");
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00016496 File Offset: 0x00014696
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write60_mdSmsSend_gInHeaders((object[])objectToSerialize);
		}
	}
}
