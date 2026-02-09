using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000124 RID: 292
	public sealed class ArrayOfObjectSerializer287 : XmlSerializer1
	{
		// Token: 0x060004E1 RID: 1249 RVA: 0x00018191 File Offset: 0x00016391
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSchoolCountResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x000181A3 File Offset: 0x000163A3
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read148_Item();
		}
	}
}
