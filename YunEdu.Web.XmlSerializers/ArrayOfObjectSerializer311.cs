using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200013C RID: 316
	public sealed class ArrayOfObjectSerializer311 : XmlSerializer1
	{
		// Token: 0x06000529 RID: 1321 RVA: 0x00018581 File Offset: 0x00016781
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAgeCountResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00018593 File Offset: 0x00016793
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read160_GetAgeCountResponseOutHeaders();
		}
	}
}
