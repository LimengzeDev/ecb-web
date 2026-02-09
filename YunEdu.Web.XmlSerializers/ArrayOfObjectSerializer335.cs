using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000154 RID: 340
	public sealed class ArrayOfObjectSerializer335 : XmlSerializer1
	{
		// Token: 0x06000571 RID: 1393 RVA: 0x00018971 File Offset: 0x00016B71
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataSetResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00018983 File Offset: 0x00016B83
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read172_GetDataSetResponseOutHeaders();
		}
	}
}
