using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000131 RID: 305
	public sealed class ArrayOfObjectSerializer300 : XmlSerializer1
	{
		// Token: 0x06000508 RID: 1288 RVA: 0x000183B0 File Offset: 0x000165B0
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAddInfomationCount", "http://www.jxteacher.com/");
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x000183C2 File Offset: 0x000165C2
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write155_GetAddInfomationCount((object[])objectToSerialize);
		}
	}
}
