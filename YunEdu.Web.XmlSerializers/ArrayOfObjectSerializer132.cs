using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000089 RID: 137
	public sealed class ArrayOfObjectSerializer132 : XmlSerializer1
	{
		// Token: 0x06000310 RID: 784 RVA: 0x00016820 File Offset: 0x00014A20
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("msgid", "http://tempuri.org/");
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00016832 File Offset: 0x00014A32
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write71_msgid((object[])objectToSerialize);
		}
	}
}
