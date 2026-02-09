using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200015B RID: 347
	public sealed class ArrayOfObjectSerializer342 : XmlSerializer1
	{
		// Token: 0x06000586 RID: 1414 RVA: 0x00018A94 File Offset: 0x00016C94
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserInfomationInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x00018AA6 File Offset: 0x00016CA6
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write176_GetUserInfomationInHeaders((object[])objectToSerialize);
		}
	}
}
