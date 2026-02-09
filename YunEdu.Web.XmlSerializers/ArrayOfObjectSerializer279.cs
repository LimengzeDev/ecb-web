using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200011C RID: 284
	public sealed class ArrayOfObjectSerializer279 : XmlSerializer1
	{
		// Token: 0x060004C9 RID: 1225 RVA: 0x00018041 File Offset: 0x00016241
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserStatusResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00018053 File Offset: 0x00016253
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read144_Item();
		}
	}
}
