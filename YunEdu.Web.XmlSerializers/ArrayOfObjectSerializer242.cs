using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000F7 RID: 247
	public sealed class ArrayOfObjectSerializer242 : XmlSerializer1
	{
		// Token: 0x0600045A RID: 1114 RVA: 0x00017A2C File Offset: 0x00015C2C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetStatisticsInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00017A3E File Offset: 0x00015C3E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write126_GetStatisticsInHeaders((object[])objectToSerialize);
		}
	}
}
