using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x0200047F RID: 1151
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
	[Serializable]
	public class CT_Array
	{
		// Token: 0x1700107F RID: 4223
		// (get) Token: 0x06002D9B RID: 11675 RVA: 0x00076DA2 File Offset: 0x00074FA2
		// (set) Token: 0x06002D9C RID: 11676 RVA: 0x00076DAA File Offset: 0x00074FAA
		[XmlElement("ui1", typeof(byte))]
		[XmlElement("date", typeof(DateTime))]
		[XmlElement("i1", typeof(sbyte))]
		[XmlElement("i4", typeof(int))]
		[XmlElement("bool", typeof(bool))]
		[XmlElement("bstr", typeof(string))]
		[XmlElement("cy", typeof(string))]
		[XmlElement("decimal", typeof(decimal))]
		[XmlElement("error", typeof(string))]
		[XmlElement("i2", typeof(short))]
		[XmlElement("ui2", typeof(ushort))]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("r4", typeof(float))]
		[XmlElement("r8", typeof(double))]
		[XmlElement("int", typeof(int))]
		[XmlElement("ui4", typeof(uint))]
		[XmlElement("uint", typeof(uint))]
		[XmlElement("variant", typeof(CT_Variant))]
		public object[] Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x17001080 RID: 4224
		// (get) Token: 0x06002D9D RID: 11677 RVA: 0x00076DB3 File Offset: 0x00074FB3
		// (set) Token: 0x06002D9E RID: 11678 RVA: 0x00076DBB File Offset: 0x00074FBB
		[XmlIgnore]
		public ItemsChoiceType[] ItemsElementName
		{
			get
			{
				return this.itemsElementNameField;
			}
			set
			{
				this.itemsElementNameField = value;
			}
		}

		// Token: 0x17001081 RID: 4225
		// (get) Token: 0x06002D9F RID: 11679 RVA: 0x00076DC4 File Offset: 0x00074FC4
		// (set) Token: 0x06002DA0 RID: 11680 RVA: 0x00076DCC File Offset: 0x00074FCC
		[XmlAttribute]
		public int lBounds
		{
			get
			{
				return this.lBoundsField;
			}
			set
			{
				this.lBoundsField = value;
			}
		}

		// Token: 0x17001082 RID: 4226
		// (get) Token: 0x06002DA1 RID: 11681 RVA: 0x00076DD5 File Offset: 0x00074FD5
		// (set) Token: 0x06002DA2 RID: 11682 RVA: 0x00076DDD File Offset: 0x00074FDD
		[XmlAttribute]
		public int uBounds
		{
			get
			{
				return this.uBoundsField;
			}
			set
			{
				this.uBoundsField = value;
			}
		}

		// Token: 0x17001083 RID: 4227
		// (get) Token: 0x06002DA3 RID: 11683 RVA: 0x00076DE6 File Offset: 0x00074FE6
		// (set) Token: 0x06002DA4 RID: 11684 RVA: 0x00076DEE File Offset: 0x00074FEE
		[XmlAttribute]
		public ST_ArrayBaseType baseType
		{
			get
			{
				return this.baseTypeField;
			}
			set
			{
				this.baseTypeField = value;
			}
		}

		// Token: 0x04001CF2 RID: 7410
		private object[] itemsField;

		// Token: 0x04001CF3 RID: 7411
		private ItemsChoiceType[] itemsElementNameField;

		// Token: 0x04001CF4 RID: 7412
		private int lBoundsField;

		// Token: 0x04001CF5 RID: 7413
		private int uBoundsField;

		// Token: 0x04001CF6 RID: 7414
		private ST_ArrayBaseType baseTypeField;
	}
}
