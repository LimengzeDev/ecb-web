using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000171 RID: 369
	public sealed class ArrayOfObjectSerializer364 : XmlSerializer1
	{
		// Token: 0x060005C8 RID: 1480 RVA: 0x00018E30 File Offset: 0x00017030
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserStatus", "http://www.jxteacher.com/");
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00018E42 File Offset: 0x00017042
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write187_GetUserStatus((object[])objectToSerialize);
		}
	}
}
