using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000F3 RID: 243
	public sealed class ArrayOfObjectSerializer238 : XmlSerializer1
	{
		// Token: 0x0600044E RID: 1102 RVA: 0x00017984 File Offset: 0x00015B84
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("CheckIdCardInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00017996 File Offset: 0x00015B96
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write124_CheckIdCardInHeaders((object[])objectToSerialize);
		}
	}
}
