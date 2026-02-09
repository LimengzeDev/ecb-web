using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200012C RID: 300
	public sealed class ArrayOfObjectSerializer295 : XmlSerializer1
	{
		// Token: 0x060004F9 RID: 1273 RVA: 0x000182E1 File Offset: 0x000164E1
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserCountResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x000182F3 File Offset: 0x000164F3
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read152_GetUserCountResponseOutHeaders();
		}
	}
}
