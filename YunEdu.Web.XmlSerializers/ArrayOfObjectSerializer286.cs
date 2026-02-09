using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000123 RID: 291
	public sealed class ArrayOfObjectSerializer286 : XmlSerializer1
	{
		// Token: 0x060004DE RID: 1246 RVA: 0x00018164 File Offset: 0x00016364
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSchoolCountInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00018176 File Offset: 0x00016376
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write148_GetSchoolCountInHeaders((object[])objectToSerialize);
		}
	}
}
