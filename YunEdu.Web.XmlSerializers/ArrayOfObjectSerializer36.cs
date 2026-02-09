using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000029 RID: 41
	public sealed class ArrayOfObjectSerializer36 : XmlSerializer1
	{
		// Token: 0x060001F0 RID: 496 RVA: 0x00015860 File Offset: 0x00013A60
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdMmsReceive", "http://tempuri.org/");
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00015872 File Offset: 0x00013A72
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write23_mdMmsReceive((object[])objectToSerialize);
		}
	}
}
