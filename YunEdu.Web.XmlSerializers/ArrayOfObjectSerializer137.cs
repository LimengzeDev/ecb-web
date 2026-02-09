using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200008E RID: 142
	public sealed class ArrayOfObjectSerializer137 : XmlSerializer1
	{
		// Token: 0x0600031F RID: 799 RVA: 0x000168F5 File Offset: 0x00014AF5
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("balanceResponse", "http://tempuri.org/");
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00016907 File Offset: 0x00014B07
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read73_balanceResponse();
		}
	}
}
