using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200012D RID: 301
	public sealed class ArrayOfObjectSerializer296 : XmlSerializer1
	{
		// Token: 0x060004FC RID: 1276 RVA: 0x00018308 File Offset: 0x00016508
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAuditCount", "http://www.jxteacher.com/");
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x0001831A File Offset: 0x0001651A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write153_GetAuditCount((object[])objectToSerialize);
		}
	}
}
