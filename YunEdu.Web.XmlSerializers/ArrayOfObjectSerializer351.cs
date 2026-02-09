using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000164 RID: 356
	public sealed class ArrayOfObjectSerializer351 : XmlSerializer1
	{
		// Token: 0x060005A1 RID: 1441 RVA: 0x00018C11 File Offset: 0x00016E11
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("DelUserInfoAndAddToHistoryResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x00018C23 File Offset: 0x00016E23
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read180_Item();
		}
	}
}
