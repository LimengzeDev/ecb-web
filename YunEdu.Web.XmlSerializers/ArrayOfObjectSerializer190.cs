using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000C3 RID: 195
	public sealed class ArrayOfObjectSerializer190 : XmlSerializer1
	{
		// Token: 0x060003BE RID: 958 RVA: 0x000171A4 File Offset: 0x000153A4
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("RECSMSInHeaders", "http://tempuri.org/");
		}

		// Token: 0x060003BF RID: 959 RVA: 0x000171B6 File Offset: 0x000153B6
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write100_RECSMSInHeaders((object[])objectToSerialize);
		}
	}
}
