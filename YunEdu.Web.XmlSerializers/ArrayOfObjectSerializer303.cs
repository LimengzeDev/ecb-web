using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000134 RID: 308
	public sealed class ArrayOfObjectSerializer303 : XmlSerializer1
	{
		// Token: 0x06000511 RID: 1297 RVA: 0x00018431 File Offset: 0x00016631
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAddInfomationCountResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00018443 File Offset: 0x00016643
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read156_Item();
		}
	}
}
