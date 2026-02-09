using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000115 RID: 277
	public sealed class ArrayOfObjectSerializer272 : XmlSerializer1
	{
		// Token: 0x060004B4 RID: 1204 RVA: 0x00017F18 File Offset: 0x00016118
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataCount", "http://www.jxteacher.com/");
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00017F2A File Offset: 0x0001612A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write141_GetDataCount((object[])objectToSerialize);
		}
	}
}
