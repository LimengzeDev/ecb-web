using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000175 RID: 373
	public sealed class ArrayOfObjectSerializer368 : XmlSerializer1
	{
		// Token: 0x060005D4 RID: 1492 RVA: 0x00018ED8 File Offset: 0x000170D8
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserColumnToStr", "http://www.jxteacher.com/");
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00018EEA File Offset: 0x000170EA
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write189_GetUserColumnToStr((object[])objectToSerialize);
		}
	}
}
