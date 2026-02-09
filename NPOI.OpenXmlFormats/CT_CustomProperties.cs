using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x020003DF RID: 991
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/custom-properties")]
	[XmlRoot("Properties", Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/custom-properties", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_CustomProperties
	{
		// Token: 0x060026ED RID: 9965 RVA: 0x0006A016 File Offset: 0x00068216
		public CT_CustomProperties()
		{
			this.propertyField = new List<CT_Property>();
		}

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x060026EE RID: 9966 RVA: 0x0006A029 File Offset: 0x00068229
		// (set) Token: 0x060026EF RID: 9967 RVA: 0x0006A031 File Offset: 0x00068231
		[XmlElement("property")]
		public List<CT_Property> property
		{
			get
			{
				return this.propertyField;
			}
			set
			{
				this.propertyField = value;
			}
		}

		// Token: 0x060026F0 RID: 9968 RVA: 0x0006A03A File Offset: 0x0006823A
		public int sizeOfPropertyArray()
		{
			return this.propertyField.Count;
		}

		// Token: 0x060026F1 RID: 9969 RVA: 0x0006A048 File Offset: 0x00068248
		public CT_Property AddNewProperty()
		{
			CT_Property ct_Property = new CT_Property();
			this.propertyField.Add(ct_Property);
			return ct_Property;
		}

		// Token: 0x060026F2 RID: 9970 RVA: 0x0006A068 File Offset: 0x00068268
		public CT_Property GetPropertyArray(int index)
		{
			return this.propertyField[index];
		}

		// Token: 0x060026F3 RID: 9971 RVA: 0x0006A076 File Offset: 0x00068276
		public List<CT_Property> GetPropertyList()
		{
			return this.propertyField;
		}

		// Token: 0x060026F4 RID: 9972 RVA: 0x0006A080 File Offset: 0x00068280
		public CT_Property GetProperty(string name)
		{
			for (int i = 0; i < this.propertyField.Count; i++)
			{
				if (this.propertyField[i].name.Equals(name, StringComparison.InvariantCultureIgnoreCase))
				{
					return this.propertyField[i];
				}
			}
			return null;
		}

		// Token: 0x060026F5 RID: 9973 RVA: 0x0006A0CC File Offset: 0x000682CC
		public CT_CustomProperties Copy()
		{
			CT_CustomProperties ct_CustomProperties = new CT_CustomProperties();
			ct_CustomProperties.propertyField = new List<CT_Property>();
			foreach (CT_Property item in this.propertyField)
			{
				ct_CustomProperties.propertyField.Add(item);
			}
			return ct_CustomProperties;
		}

		// Token: 0x040018BE RID: 6334
		private List<CT_Property> propertyField;
	}
}
