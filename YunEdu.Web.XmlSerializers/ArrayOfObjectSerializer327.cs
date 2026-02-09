using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200014C RID: 332
	public sealed class ArrayOfObjectSerializer327 : XmlSerializer1
	{
		// Token: 0x06000559 RID: 1369 RVA: 0x00018821 File Offset: 0x00016A21
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("CheckIdCardResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00018833 File Offset: 0x00016A33
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read168_CheckIdCardResponseOutHeaders();
		}
	}
}
