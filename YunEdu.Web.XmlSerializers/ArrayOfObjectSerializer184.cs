using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000BD RID: 189
	public sealed class ArrayOfObjectSerializer184 : XmlSerializer1
	{
		// Token: 0x060003AC RID: 940 RVA: 0x000170A8 File Offset: 0x000152A8
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("UDPSIGNEX", "http://tempuri.org/");
		}

		// Token: 0x060003AD RID: 941 RVA: 0x000170BA File Offset: 0x000152BA
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write97_UDPSIGNEX((object[])objectToSerialize);
		}
	}
}
