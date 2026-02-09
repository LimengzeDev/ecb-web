using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200000E RID: 14
	public sealed class ArrayOfObjectSerializer9 : XmlSerializer1
	{
		// Token: 0x0600019F RID: 415 RVA: 0x000153F5 File Offset: 0x000135F5
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mmsFileMTResponse", "http://tempuri.org/");
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00015407 File Offset: 0x00013607
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read9_mmsFileMTResponse();
		}
	}
}
