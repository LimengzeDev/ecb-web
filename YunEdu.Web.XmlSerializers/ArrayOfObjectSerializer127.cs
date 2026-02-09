using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000084 RID: 132
	public sealed class ArrayOfObjectSerializer127 : XmlSerializer1
	{
		// Token: 0x06000301 RID: 769 RVA: 0x00016751 File Offset: 0x00014951
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("report2ResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00016763 File Offset: 0x00014963
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read68_report2ResponseOutHeaders();
		}
	}
}
