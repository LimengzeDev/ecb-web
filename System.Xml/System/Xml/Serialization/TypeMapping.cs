using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200014D RID: 333
	internal abstract class TypeMapping : Mapping
	{
		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06001756 RID: 5974 RVA: 0x0006794E File Offset: 0x00065B4E
		// (set) Token: 0x06001757 RID: 5975 RVA: 0x00067956 File Offset: 0x00065B56
		internal bool ReferencedByTopLevelElement
		{
			get
			{
				return this.referencedByTopLevelElement;
			}
			set
			{
				this.referencedByTopLevelElement = value;
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06001758 RID: 5976 RVA: 0x0006795F File Offset: 0x00065B5F
		// (set) Token: 0x06001759 RID: 5977 RVA: 0x00067971 File Offset: 0x00065B71
		internal bool ReferencedByElement
		{
			get
			{
				return this.referencedByElement || this.referencedByTopLevelElement;
			}
			set
			{
				this.referencedByElement = value;
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x0600175A RID: 5978 RVA: 0x0006797A File Offset: 0x00065B7A
		// (set) Token: 0x0600175B RID: 5979 RVA: 0x00067982 File Offset: 0x00065B82
		internal string Namespace
		{
			get
			{
				return this.typeNs;
			}
			set
			{
				this.typeNs = value;
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x0600175C RID: 5980 RVA: 0x0006798B File Offset: 0x00065B8B
		// (set) Token: 0x0600175D RID: 5981 RVA: 0x00067993 File Offset: 0x00065B93
		internal string TypeName
		{
			get
			{
				return this.typeName;
			}
			set
			{
				this.typeName = value;
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x0600175E RID: 5982 RVA: 0x0006799C File Offset: 0x00065B9C
		// (set) Token: 0x0600175F RID: 5983 RVA: 0x000679A4 File Offset: 0x00065BA4
		internal TypeDesc TypeDesc
		{
			get
			{
				return this.typeDesc;
			}
			set
			{
				this.typeDesc = value;
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06001760 RID: 5984 RVA: 0x000679AD File Offset: 0x00065BAD
		// (set) Token: 0x06001761 RID: 5985 RVA: 0x000679B5 File Offset: 0x00065BB5
		internal bool IncludeInSchema
		{
			get
			{
				return this.includeInSchema;
			}
			set
			{
				this.includeInSchema = value;
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06001762 RID: 5986 RVA: 0x000679BE File Offset: 0x00065BBE
		// (set) Token: 0x06001763 RID: 5987 RVA: 0x000679C1 File Offset: 0x00065BC1
		internal virtual bool IsList
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06001764 RID: 5988 RVA: 0x000679C3 File Offset: 0x00065BC3
		// (set) Token: 0x06001765 RID: 5989 RVA: 0x000679CB File Offset: 0x00065BCB
		internal bool IsReference
		{
			get
			{
				return this.reference;
			}
			set
			{
				this.reference = value;
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06001766 RID: 5990 RVA: 0x000679D4 File Offset: 0x00065BD4
		internal bool IsAnonymousType
		{
			get
			{
				return this.typeName == null || this.typeName.Length == 0;
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06001767 RID: 5991 RVA: 0x000679EE File Offset: 0x00065BEE
		internal virtual string DefaultElementName
		{
			get
			{
				if (!this.IsAnonymousType)
				{
					return this.typeName;
				}
				return XmlConvert.EncodeLocalName(this.typeDesc.Name);
			}
		}

		// Token: 0x04000AD5 RID: 2773
		private TypeDesc typeDesc;

		// Token: 0x04000AD6 RID: 2774
		private string typeNs;

		// Token: 0x04000AD7 RID: 2775
		private string typeName;

		// Token: 0x04000AD8 RID: 2776
		private bool referencedByElement;

		// Token: 0x04000AD9 RID: 2777
		private bool referencedByTopLevelElement;

		// Token: 0x04000ADA RID: 2778
		private bool includeInSchema = true;

		// Token: 0x04000ADB RID: 2779
		private bool reference;
	}
}
