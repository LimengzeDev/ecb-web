using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000CF RID: 207
	public sealed class ArrayOfObjectSerializer202 : XmlSerializer1
	{
		// Token: 0x060003E2 RID: 994 RVA: 0x0001739C File Offset: 0x0001559C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("RECSMSEx_UTF8InHeaders", "http://tempuri.org/");
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x000173AE File Offset: 0x000155AE
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write106_RECSMSEx_UTF8InHeaders((object[])objectToSerialize);
		}
	}
}
