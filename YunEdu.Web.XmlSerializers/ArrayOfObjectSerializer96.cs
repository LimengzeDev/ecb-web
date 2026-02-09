using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000065 RID: 101
	public sealed class ArrayOfObjectSerializer96 : XmlSerializer1
	{
		// Token: 0x060002A4 RID: 676 RVA: 0x00016238 File Offset: 0x00014438
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdSmsSend_u", "http://tempuri.org/");
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0001624A File Offset: 0x0001444A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write53_mdSmsSend_u((object[])objectToSerialize);
		}
	}
}
