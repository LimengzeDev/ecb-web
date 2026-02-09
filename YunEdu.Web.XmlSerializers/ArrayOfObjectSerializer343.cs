using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200015C RID: 348
	public sealed class ArrayOfObjectSerializer343 : XmlSerializer1
	{
		// Token: 0x06000589 RID: 1417 RVA: 0x00018AC1 File Offset: 0x00016CC1
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserInfomationResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x00018AD3 File Offset: 0x00016CD3
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read176_Item();
		}
	}
}
