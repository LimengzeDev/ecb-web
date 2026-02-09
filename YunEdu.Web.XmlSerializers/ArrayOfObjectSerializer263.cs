using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200010C RID: 268
	public sealed class ArrayOfObjectSerializer263 : XmlSerializer1
	{
		// Token: 0x06000499 RID: 1177 RVA: 0x00017DA1 File Offset: 0x00015FA1
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("DelUserInfoAndAddToHistoryResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00017DB3 File Offset: 0x00015FB3
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read136_Item();
		}
	}
}
