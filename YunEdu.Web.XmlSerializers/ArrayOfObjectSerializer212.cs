using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000D9 RID: 217
	public sealed class ArrayOfObjectSerializer212 : XmlSerializer1
	{
		// Token: 0x06000400 RID: 1024 RVA: 0x00017540 File Offset: 0x00015740
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAddInfomationCount", "http://www.jxteacher.com/");
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00017552 File Offset: 0x00015752
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write111_GetAddInfomationCount((object[])objectToSerialize);
		}
	}
}
