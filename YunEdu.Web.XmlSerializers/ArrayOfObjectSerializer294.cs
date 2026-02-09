using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200012B RID: 299
	public sealed class ArrayOfObjectSerializer294 : XmlSerializer1
	{
		// Token: 0x060004F6 RID: 1270 RVA: 0x000182B4 File Offset: 0x000164B4
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserCountInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x000182C6 File Offset: 0x000164C6
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write152_GetUserCountInHeaders((object[])objectToSerialize);
		}
	}
}
