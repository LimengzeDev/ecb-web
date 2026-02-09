using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000099 RID: 153
	public sealed class ArrayOfObjectSerializer148 : XmlSerializer1
	{
		// Token: 0x06000340 RID: 832 RVA: 0x00016AC0 File Offset: 0x00014CC0
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SendSMSEx", "http://tempuri.org/");
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00016AD2 File Offset: 0x00014CD2
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write79_SendSMSEx((object[])objectToSerialize);
		}
	}
}
