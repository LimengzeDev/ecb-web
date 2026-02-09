using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000173 RID: 371
	public sealed class ArrayOfObjectSerializer366 : XmlSerializer1
	{
		// Token: 0x060005CE RID: 1486 RVA: 0x00018E84 File Offset: 0x00017084
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserStatusInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x00018E96 File Offset: 0x00017096
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write188_GetUserStatusInHeaders((object[])objectToSerialize);
		}
	}
}
