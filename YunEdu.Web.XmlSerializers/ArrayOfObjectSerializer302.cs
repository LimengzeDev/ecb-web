using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000133 RID: 307
	public sealed class ArrayOfObjectSerializer302 : XmlSerializer1
	{
		// Token: 0x0600050E RID: 1294 RVA: 0x00018404 File Offset: 0x00016604
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAddInfomationCountInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00018416 File Offset: 0x00016616
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write156_GetAddInfomationCountInHeaders((object[])objectToSerialize);
		}
	}
}
