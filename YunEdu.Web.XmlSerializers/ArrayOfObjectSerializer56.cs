using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200003D RID: 61
	public sealed class ArrayOfObjectSerializer56 : XmlSerializer1
	{
		// Token: 0x0600022C RID: 556 RVA: 0x00015BA8 File Offset: 0x00013DA8
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("Register", "http://tempuri.org/");
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00015BBA File Offset: 0x00013DBA
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write33_Register((object[])objectToSerialize);
		}
	}
}
