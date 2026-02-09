using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000DC RID: 220
	public sealed class ArrayOfObjectSerializer215 : XmlSerializer1
	{
		// Token: 0x06000409 RID: 1033 RVA: 0x000175C1 File Offset: 0x000157C1
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAddInfomationCountResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x000175D3 File Offset: 0x000157D3
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read112_Item();
		}
	}
}
