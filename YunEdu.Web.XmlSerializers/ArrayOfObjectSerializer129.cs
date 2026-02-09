using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000086 RID: 134
	public sealed class ArrayOfObjectSerializer129 : XmlSerializer1
	{
		// Token: 0x06000307 RID: 775 RVA: 0x000167A5 File Offset: 0x000149A5
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("report2DESResponse", "http://tempuri.org/");
		}

		// Token: 0x06000308 RID: 776 RVA: 0x000167B7 File Offset: 0x000149B7
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read69_report2DESResponse();
		}
	}
}
