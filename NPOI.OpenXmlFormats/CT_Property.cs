using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x020003E0 RID: 992
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/custom-properties")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/custom-properties", IsNullable = true)]
	[Serializable]
	public class CT_Property
	{
		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x060026F6 RID: 9974 RVA: 0x0006A138 File Offset: 0x00068338
		// (set) Token: 0x060026F7 RID: 9975 RVA: 0x0006A140 File Offset: 0x00068340
		[XmlElement("blob", typeof(byte[]), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes", DataType = "base64Binary")]
		[XmlElement("oblob", typeof(byte[]), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes", DataType = "base64Binary")]
		[XmlElement("array", typeof(CT_Array), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("bool", typeof(bool), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("bstr", typeof(string), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("cf", typeof(CT_Cf), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("clsid", typeof(string), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("cy", typeof(string), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("date", typeof(DateTime), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("decimal", typeof(decimal), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("empty", typeof(CT_Empty), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("error", typeof(string), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("filetime", typeof(DateTime), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("i1", typeof(sbyte), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("i2", typeof(short), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("i4", typeof(int), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("i8", typeof(long), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("int", typeof(int), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("lpstr", typeof(string), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("lpwstr", typeof(string), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("null", typeof(CT_Null), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("ui8", typeof(ulong), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("ostorage", typeof(byte[]), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes", DataType = "base64Binary")]
		[XmlElement("ostream", typeof(byte[]), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes", DataType = "base64Binary")]
		[XmlElement("r4", typeof(float), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("r8", typeof(double), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("storage", typeof(byte[]), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes", DataType = "base64Binary")]
		[XmlElement("stream", typeof(byte[]), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes", DataType = "base64Binary")]
		[XmlElement("ui1", typeof(byte), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("ui2", typeof(ushort), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("ui4", typeof(uint), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("uint", typeof(uint), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("vector", typeof(CT_Vector), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlElement("vstream", typeof(CT_Vstream), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		[XmlChoiceIdentifier("ItemElementName")]
		public object Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x060026F8 RID: 9976 RVA: 0x0006A149 File Offset: 0x00068349
		// (set) Token: 0x060026F9 RID: 9977 RVA: 0x0006A151 File Offset: 0x00068351
		[XmlIgnore]
		public ItemChoiceType ItemElementName
		{
			get
			{
				return this.itemElementNameField;
			}
			set
			{
				this.itemElementNameField = value;
			}
		}

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x060026FA RID: 9978 RVA: 0x0006A15A File Offset: 0x0006835A
		// (set) Token: 0x060026FB RID: 9979 RVA: 0x0006A162 File Offset: 0x00068362
		[XmlAttribute]
		public string fmtid
		{
			get
			{
				return this.fmtidField;
			}
			set
			{
				this.fmtidField = value;
			}
		}

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x060026FC RID: 9980 RVA: 0x0006A16B File Offset: 0x0006836B
		// (set) Token: 0x060026FD RID: 9981 RVA: 0x0006A173 File Offset: 0x00068373
		[XmlAttribute]
		public int pid
		{
			get
			{
				return this.pidField;
			}
			set
			{
				this.pidField = value;
			}
		}

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x060026FE RID: 9982 RVA: 0x0006A17C File Offset: 0x0006837C
		// (set) Token: 0x060026FF RID: 9983 RVA: 0x0006A184 File Offset: 0x00068384
		[XmlAttribute]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x06002700 RID: 9984 RVA: 0x0006A18D File Offset: 0x0006838D
		// (set) Token: 0x06002701 RID: 9985 RVA: 0x0006A195 File Offset: 0x00068395
		[XmlAttribute]
		public string linkTarget
		{
			get
			{
				return this.linkTargetField;
			}
			set
			{
				this.linkTargetField = value;
			}
		}

		// Token: 0x06002702 RID: 9986 RVA: 0x0006A1A0 File Offset: 0x000683A0
		public override bool Equals(object obj)
		{
			if (!(obj is CT_Property))
			{
				return false;
			}
			CT_Property ct_Property = (CT_Property)obj;
			return !(ct_Property.fmtidField != this.fmtidField) && ct_Property.itemElementNameField == this.itemElementNameField && ct_Property.itemField == this.itemField && !(ct_Property.linkTargetField != this.linkTargetField) && !(ct_Property.nameField != this.nameField) && ct_Property.pidField == this.pidField;
		}

		// Token: 0x06002703 RID: 9987 RVA: 0x0006A224 File Offset: 0x00068424
		public override int GetHashCode()
		{
			return this.pidField.GetHashCode();
		}

		// Token: 0x06002704 RID: 9988 RVA: 0x0006A231 File Offset: 0x00068431
		public override string ToString()
		{
			return string.Format("[CT_Property][pid={0},name={1}]", this.pidField, this.nameField);
		}

		// Token: 0x06002705 RID: 9989 RVA: 0x0006A24E File Offset: 0x0006844E
		public bool IsSetLpwstr()
		{
			throw new NotImplementedException();
		}

		// Token: 0x040018BF RID: 6335
		private object itemField;

		// Token: 0x040018C0 RID: 6336
		private ItemChoiceType itemElementNameField;

		// Token: 0x040018C1 RID: 6337
		private string fmtidField;

		// Token: 0x040018C2 RID: 6338
		private int pidField;

		// Token: 0x040018C3 RID: 6339
		private string nameField;

		// Token: 0x040018C4 RID: 6340
		private string linkTargetField;
	}
}
