using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200008F RID: 143
	public sealed class ArrayOfObjectSerializer138 : XmlSerializer1
	{
		// Token: 0x06000322 RID: 802 RVA: 0x0001691C File Offset: 0x00014B1C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("balanceInHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0001692E File Offset: 0x00014B2E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write74_balanceInHeaders((object[])objectToSerialize);
		}
	}
}
