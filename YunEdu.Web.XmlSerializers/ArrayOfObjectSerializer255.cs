using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000104 RID: 260
	public sealed class ArrayOfObjectSerializer255 : XmlSerializer1
	{
		// Token: 0x06000481 RID: 1153 RVA: 0x00017C51 File Offset: 0x00015E51
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserInfomationResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00017C63 File Offset: 0x00015E63
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read132_Item();
		}
	}
}
