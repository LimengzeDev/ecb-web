using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000106 RID: 262
	public sealed class ArrayOfObjectSerializer257 : XmlSerializer1
	{
		// Token: 0x06000487 RID: 1159 RVA: 0x00017CA5 File Offset: 0x00015EA5
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetTeacherInfomationResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00017CB7 File Offset: 0x00015EB7
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read133_GetTeacherInfomationResponse();
		}
	}
}
