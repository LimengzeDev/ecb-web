using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000053 RID: 83
	public sealed class ArrayOfObjectSerializer78 : XmlSerializer1
	{
		// Token: 0x0600026E RID: 622 RVA: 0x00015F44 File Offset: 0x00014144
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAllInfo2InHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00015F56 File Offset: 0x00014156
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write44_GetAllInfo2InHeaders((object[])objectToSerialize);
		}
	}
}
