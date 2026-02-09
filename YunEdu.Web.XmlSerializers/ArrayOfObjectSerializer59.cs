using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000040 RID: 64
	public sealed class ArrayOfObjectSerializer59 : XmlSerializer1
	{
		// Token: 0x06000235 RID: 565 RVA: 0x00015C29 File Offset: 0x00013E29
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("RegisterResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00015C3B File Offset: 0x00013E3B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read34_RegisterResponseOutHeaders();
		}
	}
}
