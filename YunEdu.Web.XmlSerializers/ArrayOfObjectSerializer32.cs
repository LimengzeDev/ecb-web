using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000025 RID: 37
	public sealed class ArrayOfObjectSerializer32 : XmlSerializer1
	{
		// Token: 0x060001E4 RID: 484 RVA: 0x000157B8 File Offset: 0x000139B8
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdFaxSend", "http://tempuri.org/");
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x000157CA File Offset: 0x000139CA
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write21_mdFaxSend((object[])objectToSerialize);
		}
	}
}
