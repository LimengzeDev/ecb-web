using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000101 RID: 257
	public sealed class ArrayOfObjectSerializer252 : XmlSerializer1
	{
		// Token: 0x06000478 RID: 1144 RVA: 0x00017BD0 File Offset: 0x00015DD0
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserInfomation", "http://www.jxteacher.com/");
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00017BE2 File Offset: 0x00015DE2
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write131_GetUserInfomation((object[])objectToSerialize);
		}
	}
}
