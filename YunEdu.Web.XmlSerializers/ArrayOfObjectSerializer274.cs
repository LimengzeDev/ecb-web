using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000117 RID: 279
	public sealed class ArrayOfObjectSerializer274 : XmlSerializer1
	{
		// Token: 0x060004BA RID: 1210 RVA: 0x00017F6C File Offset: 0x0001616C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataCountInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00017F7E File Offset: 0x0001617E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write142_GetDataCountInHeaders((object[])objectToSerialize);
		}
	}
}
