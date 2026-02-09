using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000030 RID: 48
	public sealed class ArrayOfObjectSerializer43 : XmlSerializer1
	{
		// Token: 0x06000205 RID: 517 RVA: 0x00015989 File Offset: 0x00013B89
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("MongateCsSpSendSmsNewResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0001599B File Offset: 0x00013B9B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read26_Item();
		}
	}
}
