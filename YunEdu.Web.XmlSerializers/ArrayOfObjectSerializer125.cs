using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000082 RID: 130
	public sealed class ArrayOfObjectSerializer125 : XmlSerializer1
	{
		// Token: 0x060002FB RID: 763 RVA: 0x000166FD File Offset: 0x000148FD
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("report2Response", "http://tempuri.org/");
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0001670F File Offset: 0x0001490F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read67_report2Response();
		}
	}
}
