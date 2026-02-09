using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200017C RID: 380
	public sealed class ArrayOfObjectSerializer375 : XmlSerializer1
	{
		// Token: 0x060005E9 RID: 1513 RVA: 0x00019001 File Offset: 0x00017201
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSchoolCountResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x00019013 File Offset: 0x00017213
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read192_Item();
		}
	}
}
