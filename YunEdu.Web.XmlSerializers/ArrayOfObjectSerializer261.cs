using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200010A RID: 266
	public sealed class ArrayOfObjectSerializer261 : XmlSerializer1
	{
		// Token: 0x06000493 RID: 1171 RVA: 0x00017D4D File Offset: 0x00015F4D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("DelUserInfoAndAddToHistoryResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00017D5F File Offset: 0x00015F5F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read135_Item();
		}
	}
}
