using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000159 RID: 345
	public sealed class ArrayOfObjectSerializer340 : XmlSerializer1
	{
		// Token: 0x06000580 RID: 1408 RVA: 0x00018A40 File Offset: 0x00016C40
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserInfomation", "http://www.jxteacher.com/");
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00018A52 File Offset: 0x00016C52
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write175_GetUserInfomation((object[])objectToSerialize);
		}
	}
}
