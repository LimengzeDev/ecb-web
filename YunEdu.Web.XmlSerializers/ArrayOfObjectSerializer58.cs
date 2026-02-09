using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200003F RID: 63
	public sealed class ArrayOfObjectSerializer58 : XmlSerializer1
	{
		// Token: 0x06000232 RID: 562 RVA: 0x00015BFC File Offset: 0x00013DFC
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("RegisterInHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00015C0E File Offset: 0x00013E0E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write34_RegisterInHeaders((object[])objectToSerialize);
		}
	}
}
