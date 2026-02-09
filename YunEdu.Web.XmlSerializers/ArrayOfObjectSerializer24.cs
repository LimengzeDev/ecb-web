using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200001D RID: 29
	public sealed class ArrayOfObjectSerializer24 : XmlSerializer1
	{
		// Token: 0x060001CC RID: 460 RVA: 0x00015668 File Offset: 0x00013868
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdMmsSendF", "http://tempuri.org/");
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0001567A File Offset: 0x0001387A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write17_mdMmsSendF((object[])objectToSerialize);
		}
	}
}
