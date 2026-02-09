using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200016B RID: 363
	public sealed class ArrayOfObjectSerializer358 : XmlSerializer1
	{
		// Token: 0x060005B6 RID: 1462 RVA: 0x00018D34 File Offset: 0x00016F34
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x00018D46 File Offset: 0x00016F46
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write184_GetDataInHeaders((object[])objectToSerialize);
		}
	}
}
