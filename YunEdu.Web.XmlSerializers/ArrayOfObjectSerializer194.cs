using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000C7 RID: 199
	public sealed class ArrayOfObjectSerializer194 : XmlSerializer1
	{
		// Token: 0x060003CA RID: 970 RVA: 0x0001724C File Offset: 0x0001544C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("RECSMSExInHeaders", "http://tempuri.org/");
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0001725E File Offset: 0x0001545E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write102_RECSMSExInHeaders((object[])objectToSerialize);
		}
	}
}
