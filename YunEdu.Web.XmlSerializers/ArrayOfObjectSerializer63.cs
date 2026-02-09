using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000044 RID: 68
	public sealed class ArrayOfObjectSerializer63 : XmlSerializer1
	{
		// Token: 0x06000241 RID: 577 RVA: 0x00015CD1 File Offset: 0x00013ED1
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetFlagResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00015CE3 File Offset: 0x00013EE3
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read36_GetFlagResponseOutHeaders();
		}
	}
}
