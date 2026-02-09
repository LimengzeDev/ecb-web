using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200013B RID: 315
	public sealed class ArrayOfObjectSerializer310 : XmlSerializer1
	{
		// Token: 0x06000526 RID: 1318 RVA: 0x00018554 File Offset: 0x00016754
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAgeCountInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00018566 File Offset: 0x00016766
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write160_GetAgeCountInHeaders((object[])objectToSerialize);
		}
	}
}
