using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200011D RID: 285
	public sealed class ArrayOfObjectSerializer280 : XmlSerializer1
	{
		// Token: 0x060004CC RID: 1228 RVA: 0x00018068 File Offset: 0x00016268
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserColumnToStr", "http://www.jxteacher.com/");
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0001807A File Offset: 0x0001627A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write145_GetUserColumnToStr((object[])objectToSerialize);
		}
	}
}
