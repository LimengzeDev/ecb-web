using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000103 RID: 259
	public sealed class ArrayOfObjectSerializer254 : XmlSerializer1
	{
		// Token: 0x0600047E RID: 1150 RVA: 0x00017C24 File Offset: 0x00015E24
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserInfomationInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00017C36 File Offset: 0x00015E36
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write132_GetUserInfomationInHeaders((object[])objectToSerialize);
		}
	}
}
