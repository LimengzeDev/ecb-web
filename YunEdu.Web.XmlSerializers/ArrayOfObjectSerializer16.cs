using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000015 RID: 21
	public sealed class ArrayOfObjectSerializer16 : XmlSerializer1
	{
		// Token: 0x060001B4 RID: 436 RVA: 0x00015518 File Offset: 0x00013718
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdMmsSend_ex", "http://tempuri.org/");
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0001552A File Offset: 0x0001372A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write13_mdMmsSend_ex((object[])objectToSerialize);
		}
	}
}
