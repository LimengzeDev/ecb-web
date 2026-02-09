using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000118 RID: 280
	public sealed class ArrayOfObjectSerializer275 : XmlSerializer1
	{
		// Token: 0x060004BD RID: 1213 RVA: 0x00017F99 File Offset: 0x00016199
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataCountResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00017FAB File Offset: 0x000161AB
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read142_GetDataCountResponseOutHeaders();
		}
	}
}
