using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000148 RID: 328
	public sealed class ArrayOfObjectSerializer323 : XmlSerializer1
	{
		// Token: 0x0600054D RID: 1357 RVA: 0x00018779 File Offset: 0x00016979
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("CheckTeacherResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0001878B File Offset: 0x0001698B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read166_CheckTeacherResponseOutHeaders();
		}
	}
}
