using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000120 RID: 288
	public sealed class ArrayOfObjectSerializer283 : XmlSerializer1
	{
		// Token: 0x060004D5 RID: 1237 RVA: 0x000180E9 File Offset: 0x000162E9
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserColumnToStrResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x000180FB File Offset: 0x000162FB
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read146_Item();
		}
	}
}
