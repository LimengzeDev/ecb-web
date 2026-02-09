using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000D4 RID: 212
	public sealed class ArrayOfObjectSerializer207 : XmlSerializer1
	{
		// Token: 0x060003F1 RID: 1009 RVA: 0x00017471 File Offset: 0x00015671
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserCountResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00017483 File Offset: 0x00015683
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read108_GetUserCountResponseOutHeaders();
		}
	}
}
