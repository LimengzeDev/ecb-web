using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000AE RID: 174
	public sealed class ArrayOfObjectSerializer169 : XmlSerializer1
	{
		// Token: 0x0600037F RID: 895 RVA: 0x00016E35 File Offset: 0x00015035
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetStatusResponse", "http://tempuri.org/");
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00016E47 File Offset: 0x00015047
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read89_GetStatusResponse();
		}
	}
}
