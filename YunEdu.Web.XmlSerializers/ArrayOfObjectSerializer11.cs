using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000010 RID: 16
	public sealed class ArrayOfObjectSerializer11 : XmlSerializer1
	{
		// Token: 0x060001A5 RID: 421 RVA: 0x00015449 File Offset: 0x00013649
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mmsFileMTResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0001545B File Offset: 0x0001365B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read10_mmsFileMTResponseOutHeaders();
		}
	}
}
