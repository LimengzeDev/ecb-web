using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000F1 RID: 241
	public sealed class ArrayOfObjectSerializer236 : XmlSerializer1
	{
		// Token: 0x06000448 RID: 1096 RVA: 0x00017930 File Offset: 0x00015B30
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("CheckIdCard", "http://www.jxteacher.com/");
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00017942 File Offset: 0x00015B42
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write123_CheckIdCard((object[])objectToSerialize);
		}
	}
}
