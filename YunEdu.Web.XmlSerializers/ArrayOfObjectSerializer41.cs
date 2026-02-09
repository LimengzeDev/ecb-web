using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200002E RID: 46
	public sealed class ArrayOfObjectSerializer41 : XmlSerializer1
	{
		// Token: 0x060001FF RID: 511 RVA: 0x00015935 File Offset: 0x00013B35
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("MongateCsSpSendSmsNewResponse", "http://tempuri.org/");
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00015947 File Offset: 0x00013B47
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read25_MongateCsSpSendSmsNewResponse();
		}
	}
}
