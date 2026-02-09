using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000493 RID: 1171
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships", IsNullable = true)]
	public class ST_RelationshipId
	{
		// Token: 0x1700109F RID: 4255
		// (get) Token: 0x06002DF6 RID: 11766 RVA: 0x0007745C File Offset: 0x0007565C
		public static string NamespaceURI
		{
			get
			{
				return "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
			}
		}
	}
}
