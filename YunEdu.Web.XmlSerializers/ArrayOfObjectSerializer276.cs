using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000119 RID: 281
	public sealed class ArrayOfObjectSerializer276 : XmlSerializer1
	{
		// Token: 0x060004C0 RID: 1216 RVA: 0x00017FC0 File Offset: 0x000161C0
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserStatus", "http://www.jxteacher.com/");
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00017FD2 File Offset: 0x000161D2
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write143_GetUserStatus((object[])objectToSerialize);
		}
	}
}
