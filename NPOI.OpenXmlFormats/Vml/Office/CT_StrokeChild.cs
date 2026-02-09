using System;
using System.ComponentModel;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005EF RID: 1519
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[Serializable]
	public class CT_StrokeChild
	{
		// Token: 0x1700173F RID: 5951
		// (get) Token: 0x06003D98 RID: 15768 RVA: 0x00090716 File Offset: 0x0008E916
		// (set) Token: 0x06003D99 RID: 15769 RVA: 0x0009071E File Offset: 0x0008E91E
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "urn:schemas-microsoft-com:vml")]
		public ST_Ext ext
		{
			get
			{
				return this.extField;
			}
			set
			{
				this.extField = value;
			}
		}

		// Token: 0x17001740 RID: 5952
		// (get) Token: 0x06003D9A RID: 15770 RVA: 0x00090727 File Offset: 0x0008E927
		[XmlIgnore]
		public bool extSpecified
		{
			get
			{
				return ST_Ext.NONE != this.extField;
			}
		}

		// Token: 0x17001741 RID: 5953
		// (get) Token: 0x06003D9B RID: 15771 RVA: 0x00090735 File Offset: 0x0008E935
		// (set) Token: 0x06003D9C RID: 15772 RVA: 0x0009073D File Offset: 0x0008E93D
		[XmlAttribute]
		public ST_TrueFalse on
		{
			get
			{
				return this.onField;
			}
			set
			{
				this.onField = value;
			}
		}

		// Token: 0x17001742 RID: 5954
		// (get) Token: 0x06003D9D RID: 15773 RVA: 0x00090746 File Offset: 0x0008E946
		// (set) Token: 0x06003D9E RID: 15774 RVA: 0x0009074E File Offset: 0x0008E94E
		[XmlIgnore]
		public bool onSpecified
		{
			get
			{
				return this.onFieldSpecified;
			}
			set
			{
				this.onFieldSpecified = value;
			}
		}

		// Token: 0x17001743 RID: 5955
		// (get) Token: 0x06003D9F RID: 15775 RVA: 0x00090757 File Offset: 0x0008E957
		// (set) Token: 0x06003DA0 RID: 15776 RVA: 0x0009075F File Offset: 0x0008E95F
		[XmlAttribute]
		public string weight
		{
			get
			{
				return this.weightField;
			}
			set
			{
				this.weightField = value;
			}
		}

		// Token: 0x17001744 RID: 5956
		// (get) Token: 0x06003DA1 RID: 15777 RVA: 0x00090768 File Offset: 0x0008E968
		// (set) Token: 0x06003DA2 RID: 15778 RVA: 0x00090770 File Offset: 0x0008E970
		[XmlAttribute]
		public string color
		{
			get
			{
				return this.colorField;
			}
			set
			{
				this.colorField = value;
			}
		}

		// Token: 0x17001745 RID: 5957
		// (get) Token: 0x06003DA3 RID: 15779 RVA: 0x00090779 File Offset: 0x0008E979
		// (set) Token: 0x06003DA4 RID: 15780 RVA: 0x00090781 File Offset: 0x0008E981
		[XmlAttribute]
		public string color2
		{
			get
			{
				return this.color2Field;
			}
			set
			{
				this.color2Field = value;
			}
		}

		// Token: 0x17001746 RID: 5958
		// (get) Token: 0x06003DA5 RID: 15781 RVA: 0x0009078A File Offset: 0x0008E98A
		// (set) Token: 0x06003DA6 RID: 15782 RVA: 0x00090792 File Offset: 0x0008E992
		[XmlAttribute]
		public string opacity
		{
			get
			{
				return this.opacityField;
			}
			set
			{
				this.opacityField = value;
			}
		}

		// Token: 0x17001747 RID: 5959
		// (get) Token: 0x06003DA7 RID: 15783 RVA: 0x0009079B File Offset: 0x0008E99B
		// (set) Token: 0x06003DA8 RID: 15784 RVA: 0x000907A3 File Offset: 0x0008E9A3
		[XmlAttribute]
		public ST_StrokeLineStyle linestyle
		{
			get
			{
				return this.linestyleField;
			}
			set
			{
				this.linestyleField = value;
			}
		}

		// Token: 0x17001748 RID: 5960
		// (get) Token: 0x06003DA9 RID: 15785 RVA: 0x000907AC File Offset: 0x0008E9AC
		// (set) Token: 0x06003DAA RID: 15786 RVA: 0x000907B4 File Offset: 0x0008E9B4
		[XmlIgnore]
		public bool linestyleSpecified
		{
			get
			{
				return this.linestyleFieldSpecified;
			}
			set
			{
				this.linestyleFieldSpecified = value;
			}
		}

		// Token: 0x17001749 RID: 5961
		// (get) Token: 0x06003DAB RID: 15787 RVA: 0x000907BD File Offset: 0x0008E9BD
		// (set) Token: 0x06003DAC RID: 15788 RVA: 0x000907C5 File Offset: 0x0008E9C5
		[XmlAttribute]
		public decimal miterlimit
		{
			get
			{
				return this.miterlimitField;
			}
			set
			{
				this.miterlimitField = value;
			}
		}

		// Token: 0x1700174A RID: 5962
		// (get) Token: 0x06003DAD RID: 15789 RVA: 0x000907CE File Offset: 0x0008E9CE
		// (set) Token: 0x06003DAE RID: 15790 RVA: 0x000907D6 File Offset: 0x0008E9D6
		[XmlIgnore]
		public bool miterlimitSpecified
		{
			get
			{
				return this.miterlimitFieldSpecified;
			}
			set
			{
				this.miterlimitFieldSpecified = value;
			}
		}

		// Token: 0x1700174B RID: 5963
		// (get) Token: 0x06003DAF RID: 15791 RVA: 0x000907DF File Offset: 0x0008E9DF
		// (set) Token: 0x06003DB0 RID: 15792 RVA: 0x000907E7 File Offset: 0x0008E9E7
		[XmlAttribute]
		public ST_StrokeJoinStyle joinstyle
		{
			get
			{
				return this.joinstyleField;
			}
			set
			{
				this.joinstyleField = value;
			}
		}

		// Token: 0x1700174C RID: 5964
		// (get) Token: 0x06003DB1 RID: 15793 RVA: 0x000907F0 File Offset: 0x0008E9F0
		// (set) Token: 0x06003DB2 RID: 15794 RVA: 0x000907F8 File Offset: 0x0008E9F8
		[XmlIgnore]
		public bool joinstyleSpecified
		{
			get
			{
				return this.joinstyleFieldSpecified;
			}
			set
			{
				this.joinstyleFieldSpecified = value;
			}
		}

		// Token: 0x1700174D RID: 5965
		// (get) Token: 0x06003DB3 RID: 15795 RVA: 0x00090801 File Offset: 0x0008EA01
		// (set) Token: 0x06003DB4 RID: 15796 RVA: 0x00090809 File Offset: 0x0008EA09
		[XmlAttribute]
		public ST_StrokeEndCap endcap
		{
			get
			{
				return this.endcapField;
			}
			set
			{
				this.endcapField = value;
			}
		}

		// Token: 0x1700174E RID: 5966
		// (get) Token: 0x06003DB5 RID: 15797 RVA: 0x00090812 File Offset: 0x0008EA12
		// (set) Token: 0x06003DB6 RID: 15798 RVA: 0x0009081A File Offset: 0x0008EA1A
		[XmlIgnore]
		public bool endcapSpecified
		{
			get
			{
				return this.endcapFieldSpecified;
			}
			set
			{
				this.endcapFieldSpecified = value;
			}
		}

		// Token: 0x1700174F RID: 5967
		// (get) Token: 0x06003DB7 RID: 15799 RVA: 0x00090823 File Offset: 0x0008EA23
		// (set) Token: 0x06003DB8 RID: 15800 RVA: 0x0009082B File Offset: 0x0008EA2B
		[XmlAttribute]
		public string dashstyle
		{
			get
			{
				return this.dashstyleField;
			}
			set
			{
				this.dashstyleField = value;
			}
		}

		// Token: 0x17001750 RID: 5968
		// (get) Token: 0x06003DB9 RID: 15801 RVA: 0x00090834 File Offset: 0x0008EA34
		// (set) Token: 0x06003DBA RID: 15802 RVA: 0x0009083C File Offset: 0x0008EA3C
		[XmlAttribute]
		public ST_TrueFalse insetpen
		{
			get
			{
				return this.insetpenField;
			}
			set
			{
				this.insetpenField = value;
			}
		}

		// Token: 0x17001751 RID: 5969
		// (get) Token: 0x06003DBB RID: 15803 RVA: 0x00090845 File Offset: 0x0008EA45
		// (set) Token: 0x06003DBC RID: 15804 RVA: 0x0009084D File Offset: 0x0008EA4D
		[XmlIgnore]
		public bool insetpenSpecified
		{
			get
			{
				return this.insetpenFieldSpecified;
			}
			set
			{
				this.insetpenFieldSpecified = value;
			}
		}

		// Token: 0x17001752 RID: 5970
		// (get) Token: 0x06003DBD RID: 15805 RVA: 0x00090856 File Offset: 0x0008EA56
		// (set) Token: 0x06003DBE RID: 15806 RVA: 0x0009085E File Offset: 0x0008EA5E
		[XmlAttribute]
		public ST_FillType filltype
		{
			get
			{
				return this.filltypeField;
			}
			set
			{
				this.filltypeField = value;
			}
		}

		// Token: 0x17001753 RID: 5971
		// (get) Token: 0x06003DBF RID: 15807 RVA: 0x00090867 File Offset: 0x0008EA67
		// (set) Token: 0x06003DC0 RID: 15808 RVA: 0x0009086F File Offset: 0x0008EA6F
		[XmlIgnore]
		public bool filltypeSpecified
		{
			get
			{
				return this.filltypeFieldSpecified;
			}
			set
			{
				this.filltypeFieldSpecified = value;
			}
		}

		// Token: 0x17001754 RID: 5972
		// (get) Token: 0x06003DC1 RID: 15809 RVA: 0x00090878 File Offset: 0x0008EA78
		// (set) Token: 0x06003DC2 RID: 15810 RVA: 0x00090880 File Offset: 0x0008EA80
		[XmlAttribute]
		public string src
		{
			get
			{
				return this.srcField;
			}
			set
			{
				this.srcField = value;
			}
		}

		// Token: 0x17001755 RID: 5973
		// (get) Token: 0x06003DC3 RID: 15811 RVA: 0x00090889 File Offset: 0x0008EA89
		// (set) Token: 0x06003DC4 RID: 15812 RVA: 0x00090891 File Offset: 0x0008EA91
		[XmlAttribute]
		public ST_ImageAspect imageaspect
		{
			get
			{
				return this.imageaspectField;
			}
			set
			{
				this.imageaspectField = value;
			}
		}

		// Token: 0x17001756 RID: 5974
		// (get) Token: 0x06003DC5 RID: 15813 RVA: 0x0009089A File Offset: 0x0008EA9A
		// (set) Token: 0x06003DC6 RID: 15814 RVA: 0x000908A2 File Offset: 0x0008EAA2
		[XmlIgnore]
		public bool imageaspectSpecified
		{
			get
			{
				return this.imageaspectFieldSpecified;
			}
			set
			{
				this.imageaspectFieldSpecified = value;
			}
		}

		// Token: 0x17001757 RID: 5975
		// (get) Token: 0x06003DC7 RID: 15815 RVA: 0x000908AB File Offset: 0x0008EAAB
		// (set) Token: 0x06003DC8 RID: 15816 RVA: 0x000908B3 File Offset: 0x0008EAB3
		[XmlAttribute]
		public string imagesize
		{
			get
			{
				return this.imagesizeField;
			}
			set
			{
				this.imagesizeField = value;
			}
		}

		// Token: 0x17001758 RID: 5976
		// (get) Token: 0x06003DC9 RID: 15817 RVA: 0x000908BC File Offset: 0x0008EABC
		// (set) Token: 0x06003DCA RID: 15818 RVA: 0x000908C4 File Offset: 0x0008EAC4
		[XmlAttribute]
		public ST_TrueFalse imagealignshape
		{
			get
			{
				return this.imagealignshapeField;
			}
			set
			{
				this.imagealignshapeField = value;
			}
		}

		// Token: 0x17001759 RID: 5977
		// (get) Token: 0x06003DCB RID: 15819 RVA: 0x000908CD File Offset: 0x0008EACD
		// (set) Token: 0x06003DCC RID: 15820 RVA: 0x000908D5 File Offset: 0x0008EAD5
		[XmlIgnore]
		public bool imagealignshapeSpecified
		{
			get
			{
				return this.imagealignshapeFieldSpecified;
			}
			set
			{
				this.imagealignshapeFieldSpecified = value;
			}
		}

		// Token: 0x1700175A RID: 5978
		// (get) Token: 0x06003DCD RID: 15821 RVA: 0x000908DE File Offset: 0x0008EADE
		// (set) Token: 0x06003DCE RID: 15822 RVA: 0x000908E6 File Offset: 0x0008EAE6
		[XmlAttribute]
		public ST_StrokeArrowType startarrow
		{
			get
			{
				return this.startarrowField;
			}
			set
			{
				this.startarrowField = value;
			}
		}

		// Token: 0x1700175B RID: 5979
		// (get) Token: 0x06003DCF RID: 15823 RVA: 0x000908EF File Offset: 0x0008EAEF
		// (set) Token: 0x06003DD0 RID: 15824 RVA: 0x000908F7 File Offset: 0x0008EAF7
		[XmlIgnore]
		public bool startarrowSpecified
		{
			get
			{
				return this.startarrowFieldSpecified;
			}
			set
			{
				this.startarrowFieldSpecified = value;
			}
		}

		// Token: 0x1700175C RID: 5980
		// (get) Token: 0x06003DD1 RID: 15825 RVA: 0x00090900 File Offset: 0x0008EB00
		// (set) Token: 0x06003DD2 RID: 15826 RVA: 0x00090908 File Offset: 0x0008EB08
		[XmlAttribute]
		public ST_StrokeArrowWidth startarrowwidth
		{
			get
			{
				return this.startarrowwidthField;
			}
			set
			{
				this.startarrowwidthField = value;
			}
		}

		// Token: 0x1700175D RID: 5981
		// (get) Token: 0x06003DD3 RID: 15827 RVA: 0x00090911 File Offset: 0x0008EB11
		// (set) Token: 0x06003DD4 RID: 15828 RVA: 0x00090919 File Offset: 0x0008EB19
		[XmlIgnore]
		public bool startarrowwidthSpecified
		{
			get
			{
				return this.startarrowwidthFieldSpecified;
			}
			set
			{
				this.startarrowwidthFieldSpecified = value;
			}
		}

		// Token: 0x1700175E RID: 5982
		// (get) Token: 0x06003DD5 RID: 15829 RVA: 0x00090922 File Offset: 0x0008EB22
		// (set) Token: 0x06003DD6 RID: 15830 RVA: 0x0009092A File Offset: 0x0008EB2A
		[XmlAttribute]
		public ST_StrokeArrowLength startarrowlength
		{
			get
			{
				return this.startarrowlengthField;
			}
			set
			{
				this.startarrowlengthField = value;
			}
		}

		// Token: 0x1700175F RID: 5983
		// (get) Token: 0x06003DD7 RID: 15831 RVA: 0x00090933 File Offset: 0x0008EB33
		// (set) Token: 0x06003DD8 RID: 15832 RVA: 0x0009093B File Offset: 0x0008EB3B
		[XmlIgnore]
		public bool startarrowlengthSpecified
		{
			get
			{
				return this.startarrowlengthFieldSpecified;
			}
			set
			{
				this.startarrowlengthFieldSpecified = value;
			}
		}

		// Token: 0x17001760 RID: 5984
		// (get) Token: 0x06003DD9 RID: 15833 RVA: 0x00090944 File Offset: 0x0008EB44
		// (set) Token: 0x06003DDA RID: 15834 RVA: 0x0009094C File Offset: 0x0008EB4C
		[XmlAttribute]
		public ST_StrokeArrowType endarrow
		{
			get
			{
				return this.endarrowField;
			}
			set
			{
				this.endarrowField = value;
			}
		}

		// Token: 0x17001761 RID: 5985
		// (get) Token: 0x06003DDB RID: 15835 RVA: 0x00090955 File Offset: 0x0008EB55
		// (set) Token: 0x06003DDC RID: 15836 RVA: 0x0009095D File Offset: 0x0008EB5D
		[XmlIgnore]
		public bool endarrowSpecified
		{
			get
			{
				return this.endarrowFieldSpecified;
			}
			set
			{
				this.endarrowFieldSpecified = value;
			}
		}

		// Token: 0x17001762 RID: 5986
		// (get) Token: 0x06003DDD RID: 15837 RVA: 0x00090966 File Offset: 0x0008EB66
		// (set) Token: 0x06003DDE RID: 15838 RVA: 0x0009096E File Offset: 0x0008EB6E
		[XmlAttribute]
		public ST_StrokeArrowWidth endarrowwidth
		{
			get
			{
				return this.endarrowwidthField;
			}
			set
			{
				this.endarrowwidthField = value;
			}
		}

		// Token: 0x17001763 RID: 5987
		// (get) Token: 0x06003DDF RID: 15839 RVA: 0x00090977 File Offset: 0x0008EB77
		// (set) Token: 0x06003DE0 RID: 15840 RVA: 0x0009097F File Offset: 0x0008EB7F
		[XmlIgnore]
		public bool endarrowwidthSpecified
		{
			get
			{
				return this.endarrowwidthFieldSpecified;
			}
			set
			{
				this.endarrowwidthFieldSpecified = value;
			}
		}

		// Token: 0x17001764 RID: 5988
		// (get) Token: 0x06003DE1 RID: 15841 RVA: 0x00090988 File Offset: 0x0008EB88
		// (set) Token: 0x06003DE2 RID: 15842 RVA: 0x00090990 File Offset: 0x0008EB90
		[XmlAttribute]
		public ST_StrokeArrowLength endarrowlength
		{
			get
			{
				return this.endarrowlengthField;
			}
			set
			{
				this.endarrowlengthField = value;
			}
		}

		// Token: 0x17001765 RID: 5989
		// (get) Token: 0x06003DE3 RID: 15843 RVA: 0x00090999 File Offset: 0x0008EB99
		// (set) Token: 0x06003DE4 RID: 15844 RVA: 0x000909A1 File Offset: 0x0008EBA1
		[XmlIgnore]
		public bool endarrowlengthSpecified
		{
			get
			{
				return this.endarrowlengthFieldSpecified;
			}
			set
			{
				this.endarrowlengthFieldSpecified = value;
			}
		}

		// Token: 0x17001766 RID: 5990
		// (get) Token: 0x06003DE5 RID: 15845 RVA: 0x000909AA File Offset: 0x0008EBAA
		// (set) Token: 0x06003DE6 RID: 15846 RVA: 0x000909B2 File Offset: 0x0008EBB2
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string href
		{
			get
			{
				return this.hrefField;
			}
			set
			{
				this.hrefField = value;
			}
		}

		// Token: 0x17001767 RID: 5991
		// (get) Token: 0x06003DE7 RID: 15847 RVA: 0x000909BB File Offset: 0x0008EBBB
		// (set) Token: 0x06003DE8 RID: 15848 RVA: 0x000909C3 File Offset: 0x0008EBC3
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string althref
		{
			get
			{
				return this.althrefField;
			}
			set
			{
				this.althrefField = value;
			}
		}

		// Token: 0x17001768 RID: 5992
		// (get) Token: 0x06003DE9 RID: 15849 RVA: 0x000909CC File Offset: 0x0008EBCC
		// (set) Token: 0x06003DEA RID: 15850 RVA: 0x000909D4 File Offset: 0x0008EBD4
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string title
		{
			get
			{
				return this.titleField;
			}
			set
			{
				this.titleField = value;
			}
		}

		// Token: 0x17001769 RID: 5993
		// (get) Token: 0x06003DEB RID: 15851 RVA: 0x000909DD File Offset: 0x0008EBDD
		// (set) Token: 0x06003DEC RID: 15852 RVA: 0x000909E5 File Offset: 0x0008EBE5
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_TrueFalse forcedash
		{
			get
			{
				return this.forcedashField;
			}
			set
			{
				this.forcedashField = value;
			}
		}

		// Token: 0x1700176A RID: 5994
		// (get) Token: 0x06003DED RID: 15853 RVA: 0x000909EE File Offset: 0x0008EBEE
		// (set) Token: 0x06003DEE RID: 15854 RVA: 0x000909F6 File Offset: 0x0008EBF6
		[XmlIgnore]
		public bool forcedashSpecified
		{
			get
			{
				return this.forcedashFieldSpecified;
			}
			set
			{
				this.forcedashFieldSpecified = value;
			}
		}

		// Token: 0x040026DB RID: 9947
		private ST_Ext extField;

		// Token: 0x040026DC RID: 9948
		private ST_TrueFalse onField;

		// Token: 0x040026DD RID: 9949
		private bool onFieldSpecified;

		// Token: 0x040026DE RID: 9950
		private string weightField;

		// Token: 0x040026DF RID: 9951
		private string colorField;

		// Token: 0x040026E0 RID: 9952
		private string color2Field;

		// Token: 0x040026E1 RID: 9953
		private string opacityField;

		// Token: 0x040026E2 RID: 9954
		private ST_StrokeLineStyle linestyleField;

		// Token: 0x040026E3 RID: 9955
		private bool linestyleFieldSpecified;

		// Token: 0x040026E4 RID: 9956
		private decimal miterlimitField;

		// Token: 0x040026E5 RID: 9957
		private bool miterlimitFieldSpecified;

		// Token: 0x040026E6 RID: 9958
		private ST_StrokeJoinStyle joinstyleField;

		// Token: 0x040026E7 RID: 9959
		private bool joinstyleFieldSpecified;

		// Token: 0x040026E8 RID: 9960
		private ST_StrokeEndCap endcapField;

		// Token: 0x040026E9 RID: 9961
		private bool endcapFieldSpecified;

		// Token: 0x040026EA RID: 9962
		private string dashstyleField;

		// Token: 0x040026EB RID: 9963
		private ST_TrueFalse insetpenField;

		// Token: 0x040026EC RID: 9964
		private bool insetpenFieldSpecified;

		// Token: 0x040026ED RID: 9965
		private ST_FillType filltypeField;

		// Token: 0x040026EE RID: 9966
		private bool filltypeFieldSpecified;

		// Token: 0x040026EF RID: 9967
		private string srcField;

		// Token: 0x040026F0 RID: 9968
		private ST_ImageAspect imageaspectField;

		// Token: 0x040026F1 RID: 9969
		private bool imageaspectFieldSpecified;

		// Token: 0x040026F2 RID: 9970
		private string imagesizeField;

		// Token: 0x040026F3 RID: 9971
		private ST_TrueFalse imagealignshapeField;

		// Token: 0x040026F4 RID: 9972
		private bool imagealignshapeFieldSpecified;

		// Token: 0x040026F5 RID: 9973
		private ST_StrokeArrowType startarrowField;

		// Token: 0x040026F6 RID: 9974
		private bool startarrowFieldSpecified;

		// Token: 0x040026F7 RID: 9975
		private ST_StrokeArrowWidth startarrowwidthField;

		// Token: 0x040026F8 RID: 9976
		private bool startarrowwidthFieldSpecified;

		// Token: 0x040026F9 RID: 9977
		private ST_StrokeArrowLength startarrowlengthField;

		// Token: 0x040026FA RID: 9978
		private bool startarrowlengthFieldSpecified;

		// Token: 0x040026FB RID: 9979
		private ST_StrokeArrowType endarrowField;

		// Token: 0x040026FC RID: 9980
		private bool endarrowFieldSpecified;

		// Token: 0x040026FD RID: 9981
		private ST_StrokeArrowWidth endarrowwidthField;

		// Token: 0x040026FE RID: 9982
		private bool endarrowwidthFieldSpecified;

		// Token: 0x040026FF RID: 9983
		private ST_StrokeArrowLength endarrowlengthField;

		// Token: 0x04002700 RID: 9984
		private bool endarrowlengthFieldSpecified;

		// Token: 0x04002701 RID: 9985
		private string hrefField;

		// Token: 0x04002702 RID: 9986
		private string althrefField;

		// Token: 0x04002703 RID: 9987
		private string titleField;

		// Token: 0x04002704 RID: 9988
		private ST_TrueFalse forcedashField;

		// Token: 0x04002705 RID: 9989
		private bool forcedashFieldSpecified;
	}
}
