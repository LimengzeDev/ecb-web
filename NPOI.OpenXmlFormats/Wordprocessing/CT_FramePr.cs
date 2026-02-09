using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002FF RID: 767
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_FramePr
	{
		// Token: 0x060020AB RID: 8363 RVA: 0x000518D8 File Offset: 0x0004FAD8
		public static CT_FramePr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FramePr ct_FramePr = new CT_FramePr();
			if (node.Attributes["w:dropCap"] != null)
			{
				ct_FramePr.dropCap = (ST_DropCap)Enum.Parse(typeof(ST_DropCap), node.Attributes["w:dropCap"].Value);
			}
			ct_FramePr.lines = XmlHelper.ReadString(node.Attributes["w:lines"]);
			ct_FramePr.w = XmlHelper.ReadULong(node.Attributes["w:w"]);
			ct_FramePr.h = XmlHelper.ReadULong(node.Attributes["w:h"]);
			ct_FramePr.vSpace = XmlHelper.ReadULong(node.Attributes["w:vSpace"]);
			ct_FramePr.hSpace = XmlHelper.ReadULong(node.Attributes["w:hSpace"]);
			if (node.Attributes["w:wrap"] != null)
			{
				ct_FramePr.wrap = (ST_Wrap)Enum.Parse(typeof(ST_Wrap), node.Attributes["w:wrap"].Value);
			}
			if (node.Attributes["w:hAnchor"] != null)
			{
				ct_FramePr.hAnchor = (ST_HAnchor)Enum.Parse(typeof(ST_HAnchor), node.Attributes["w:hAnchor"].Value);
			}
			if (node.Attributes["w:vAnchor"] != null)
			{
				ct_FramePr.vAnchor = (ST_VAnchor)Enum.Parse(typeof(ST_VAnchor), node.Attributes["w:vAnchor"].Value);
			}
			ct_FramePr.x = XmlHelper.ReadString(node.Attributes["w:x"]);
			if (node.Attributes["w:xAlign"] != null)
			{
				ct_FramePr.xAlign = (ST_XAlign)Enum.Parse(typeof(ST_XAlign), node.Attributes["w:xAlign"].Value);
			}
			ct_FramePr.y = XmlHelper.ReadString(node.Attributes["w:y"]);
			if (node.Attributes["w:yAlign"] != null)
			{
				ct_FramePr.yAlign = (ST_YAlign)Enum.Parse(typeof(ST_YAlign), node.Attributes["w:yAlign"].Value);
			}
			if (node.Attributes["w:hRule"] != null)
			{
				ct_FramePr.hRule = (ST_HeightRule)Enum.Parse(typeof(ST_HeightRule), node.Attributes["w:hRule"].Value);
			}
			if (node.Attributes["w:anchorLock"] != null)
			{
				ct_FramePr.anchorLock = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:anchorLock"].Value);
			}
			return ct_FramePr;
		}

		// Token: 0x060020AC RID: 8364 RVA: 0x00051BB8 File Offset: 0x0004FDB8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:dropCap", this.dropCap.ToString());
			XmlHelper.WriteAttribute(sw, "w:lines", this.lines);
			XmlHelper.WriteAttribute(sw, "w:w", this.w);
			XmlHelper.WriteAttribute(sw, "w:h", this.h);
			XmlHelper.WriteAttribute(sw, "w:vSpace", this.vSpace);
			XmlHelper.WriteAttribute(sw, "w:hSpace", this.hSpace);
			XmlHelper.WriteAttribute(sw, "w:wrap", this.wrap.ToString());
			XmlHelper.WriteAttribute(sw, "w:hAnchor", this.hAnchor.ToString());
			XmlHelper.WriteAttribute(sw, "w:vAnchor", this.vAnchor.ToString());
			XmlHelper.WriteAttribute(sw, "w:x", this.x);
			XmlHelper.WriteAttribute(sw, "w:xAlign", this.xAlign.ToString());
			XmlHelper.WriteAttribute(sw, "w:y", this.y);
			XmlHelper.WriteAttribute(sw, "w:yAlign", this.yAlign.ToString());
			XmlHelper.WriteAttribute(sw, "w:hRule", this.hRule.ToString());
			XmlHelper.WriteAttribute(sw, "w:anchorLock", this.anchorLock.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x060020AD RID: 8365 RVA: 0x00051D49 File Offset: 0x0004FF49
		// (set) Token: 0x060020AE RID: 8366 RVA: 0x00051D51 File Offset: 0x0004FF51
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_DropCap dropCap
		{
			get
			{
				return this.dropCapField;
			}
			set
			{
				this.dropCapField = value;
			}
		}

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x060020AF RID: 8367 RVA: 0x00051D5A File Offset: 0x0004FF5A
		// (set) Token: 0x060020B0 RID: 8368 RVA: 0x00051D62 File Offset: 0x0004FF62
		[XmlIgnore]
		public bool dropCapSpecified
		{
			get
			{
				return this.dropCapFieldSpecified;
			}
			set
			{
				this.dropCapFieldSpecified = value;
			}
		}

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x060020B1 RID: 8369 RVA: 0x00051D6B File Offset: 0x0004FF6B
		// (set) Token: 0x060020B2 RID: 8370 RVA: 0x00051D73 File Offset: 0x0004FF73
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string lines
		{
			get
			{
				return this.linesField;
			}
			set
			{
				this.linesField = value;
			}
		}

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x060020B3 RID: 8371 RVA: 0x00051D7C File Offset: 0x0004FF7C
		// (set) Token: 0x060020B4 RID: 8372 RVA: 0x00051D84 File Offset: 0x0004FF84
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong w
		{
			get
			{
				return this.wField;
			}
			set
			{
				this.wField = value;
			}
		}

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x060020B5 RID: 8373 RVA: 0x00051D8D File Offset: 0x0004FF8D
		// (set) Token: 0x060020B6 RID: 8374 RVA: 0x00051D95 File Offset: 0x0004FF95
		[XmlIgnore]
		public bool wSpecified
		{
			get
			{
				return this.wFieldSpecified;
			}
			set
			{
				this.wFieldSpecified = value;
			}
		}

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x060020B7 RID: 8375 RVA: 0x00051D9E File Offset: 0x0004FF9E
		// (set) Token: 0x060020B8 RID: 8376 RVA: 0x00051DA6 File Offset: 0x0004FFA6
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong h
		{
			get
			{
				return this.hField;
			}
			set
			{
				this.hField = value;
			}
		}

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x060020B9 RID: 8377 RVA: 0x00051DAF File Offset: 0x0004FFAF
		// (set) Token: 0x060020BA RID: 8378 RVA: 0x00051DB7 File Offset: 0x0004FFB7
		[XmlIgnore]
		public bool hSpecified
		{
			get
			{
				return this.hFieldSpecified;
			}
			set
			{
				this.hFieldSpecified = value;
			}
		}

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x060020BB RID: 8379 RVA: 0x00051DC0 File Offset: 0x0004FFC0
		// (set) Token: 0x060020BC RID: 8380 RVA: 0x00051DC8 File Offset: 0x0004FFC8
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong vSpace
		{
			get
			{
				return this.vSpaceField;
			}
			set
			{
				this.vSpaceField = value;
			}
		}

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x060020BD RID: 8381 RVA: 0x00051DD1 File Offset: 0x0004FFD1
		// (set) Token: 0x060020BE RID: 8382 RVA: 0x00051DD9 File Offset: 0x0004FFD9
		[XmlIgnore]
		public bool vSpaceSpecified
		{
			get
			{
				return this.vSpaceFieldSpecified;
			}
			set
			{
				this.vSpaceFieldSpecified = value;
			}
		}

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x060020BF RID: 8383 RVA: 0x00051DE2 File Offset: 0x0004FFE2
		// (set) Token: 0x060020C0 RID: 8384 RVA: 0x00051DEA File Offset: 0x0004FFEA
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong hSpace
		{
			get
			{
				return this.hSpaceField;
			}
			set
			{
				this.hSpaceField = value;
			}
		}

		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x060020C1 RID: 8385 RVA: 0x00051DF3 File Offset: 0x0004FFF3
		// (set) Token: 0x060020C2 RID: 8386 RVA: 0x00051DFB File Offset: 0x0004FFFB
		[XmlIgnore]
		public bool hSpaceSpecified
		{
			get
			{
				return this.hSpaceFieldSpecified;
			}
			set
			{
				this.hSpaceFieldSpecified = value;
			}
		}

		// Token: 0x17000C02 RID: 3074
		// (get) Token: 0x060020C3 RID: 8387 RVA: 0x00051E04 File Offset: 0x00050004
		// (set) Token: 0x060020C4 RID: 8388 RVA: 0x00051E0C File Offset: 0x0005000C
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Wrap wrap
		{
			get
			{
				return this.wrapField;
			}
			set
			{
				this.wrapField = value;
			}
		}

		// Token: 0x17000C03 RID: 3075
		// (get) Token: 0x060020C5 RID: 8389 RVA: 0x00051E15 File Offset: 0x00050015
		// (set) Token: 0x060020C6 RID: 8390 RVA: 0x00051E1D File Offset: 0x0005001D
		[XmlIgnore]
		public bool wrapSpecified
		{
			get
			{
				return this.wrapFieldSpecified;
			}
			set
			{
				this.wrapFieldSpecified = value;
			}
		}

		// Token: 0x17000C04 RID: 3076
		// (get) Token: 0x060020C7 RID: 8391 RVA: 0x00051E26 File Offset: 0x00050026
		// (set) Token: 0x060020C8 RID: 8392 RVA: 0x00051E2E File Offset: 0x0005002E
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_HAnchor hAnchor
		{
			get
			{
				return this.hAnchorField;
			}
			set
			{
				this.hAnchorField = value;
			}
		}

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x060020C9 RID: 8393 RVA: 0x00051E37 File Offset: 0x00050037
		// (set) Token: 0x060020CA RID: 8394 RVA: 0x00051E3F File Offset: 0x0005003F
		[XmlIgnore]
		public bool hAnchorSpecified
		{
			get
			{
				return this.hAnchorFieldSpecified;
			}
			set
			{
				this.hAnchorFieldSpecified = value;
			}
		}

		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x060020CB RID: 8395 RVA: 0x00051E48 File Offset: 0x00050048
		// (set) Token: 0x060020CC RID: 8396 RVA: 0x00051E50 File Offset: 0x00050050
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_VAnchor vAnchor
		{
			get
			{
				return this.vAnchorField;
			}
			set
			{
				this.vAnchorField = value;
			}
		}

		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x060020CD RID: 8397 RVA: 0x00051E59 File Offset: 0x00050059
		// (set) Token: 0x060020CE RID: 8398 RVA: 0x00051E61 File Offset: 0x00050061
		[XmlIgnore]
		public bool vAnchorSpecified
		{
			get
			{
				return this.vAnchorFieldSpecified;
			}
			set
			{
				this.vAnchorFieldSpecified = value;
			}
		}

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x060020CF RID: 8399 RVA: 0x00051E6A File Offset: 0x0005006A
		// (set) Token: 0x060020D0 RID: 8400 RVA: 0x00051E72 File Offset: 0x00050072
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string x
		{
			get
			{
				return this.xField;
			}
			set
			{
				this.xField = value;
			}
		}

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x060020D1 RID: 8401 RVA: 0x00051E7B File Offset: 0x0005007B
		// (set) Token: 0x060020D2 RID: 8402 RVA: 0x00051E83 File Offset: 0x00050083
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_XAlign xAlign
		{
			get
			{
				return this.xAlignField;
			}
			set
			{
				this.xAlignField = value;
			}
		}

		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x060020D3 RID: 8403 RVA: 0x00051E8C File Offset: 0x0005008C
		// (set) Token: 0x060020D4 RID: 8404 RVA: 0x00051E94 File Offset: 0x00050094
		[XmlIgnore]
		public bool xAlignSpecified
		{
			get
			{
				return this.xAlignFieldSpecified;
			}
			set
			{
				this.xAlignFieldSpecified = value;
			}
		}

		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x060020D5 RID: 8405 RVA: 0x00051E9D File Offset: 0x0005009D
		// (set) Token: 0x060020D6 RID: 8406 RVA: 0x00051EA5 File Offset: 0x000500A5
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string y
		{
			get
			{
				return this.yField;
			}
			set
			{
				this.yField = value;
			}
		}

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x060020D7 RID: 8407 RVA: 0x00051EAE File Offset: 0x000500AE
		// (set) Token: 0x060020D8 RID: 8408 RVA: 0x00051EB6 File Offset: 0x000500B6
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_YAlign yAlign
		{
			get
			{
				return this.yAlignField;
			}
			set
			{
				this.yAlignField = value;
			}
		}

		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x060020D9 RID: 8409 RVA: 0x00051EBF File Offset: 0x000500BF
		// (set) Token: 0x060020DA RID: 8410 RVA: 0x00051EC7 File Offset: 0x000500C7
		[XmlIgnore]
		public bool yAlignSpecified
		{
			get
			{
				return this.yAlignFieldSpecified;
			}
			set
			{
				this.yAlignFieldSpecified = value;
			}
		}

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x060020DB RID: 8411 RVA: 0x00051ED0 File Offset: 0x000500D0
		// (set) Token: 0x060020DC RID: 8412 RVA: 0x00051ED8 File Offset: 0x000500D8
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_HeightRule hRule
		{
			get
			{
				return this.hRuleField;
			}
			set
			{
				this.hRuleField = value;
			}
		}

		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x060020DD RID: 8413 RVA: 0x00051EE1 File Offset: 0x000500E1
		// (set) Token: 0x060020DE RID: 8414 RVA: 0x00051EE9 File Offset: 0x000500E9
		[XmlIgnore]
		public bool hRuleSpecified
		{
			get
			{
				return this.hRuleFieldSpecified;
			}
			set
			{
				this.hRuleFieldSpecified = value;
			}
		}

		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x060020DF RID: 8415 RVA: 0x00051EF2 File Offset: 0x000500F2
		// (set) Token: 0x060020E0 RID: 8416 RVA: 0x00051EFA File Offset: 0x000500FA
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff anchorLock
		{
			get
			{
				return this.anchorLockField;
			}
			set
			{
				this.anchorLockField = value;
			}
		}

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x060020E1 RID: 8417 RVA: 0x00051F03 File Offset: 0x00050103
		// (set) Token: 0x060020E2 RID: 8418 RVA: 0x00051F0B File Offset: 0x0005010B
		[XmlIgnore]
		public bool anchorLockSpecified
		{
			get
			{
				return this.anchorLockFieldSpecified;
			}
			set
			{
				this.anchorLockFieldSpecified = value;
			}
		}

		// Token: 0x040011C8 RID: 4552
		private ST_DropCap dropCapField;

		// Token: 0x040011C9 RID: 4553
		private bool dropCapFieldSpecified;

		// Token: 0x040011CA RID: 4554
		private string linesField;

		// Token: 0x040011CB RID: 4555
		private ulong wField;

		// Token: 0x040011CC RID: 4556
		private bool wFieldSpecified;

		// Token: 0x040011CD RID: 4557
		private ulong hField;

		// Token: 0x040011CE RID: 4558
		private bool hFieldSpecified;

		// Token: 0x040011CF RID: 4559
		private ulong vSpaceField;

		// Token: 0x040011D0 RID: 4560
		private bool vSpaceFieldSpecified;

		// Token: 0x040011D1 RID: 4561
		private ulong hSpaceField;

		// Token: 0x040011D2 RID: 4562
		private bool hSpaceFieldSpecified;

		// Token: 0x040011D3 RID: 4563
		private ST_Wrap wrapField;

		// Token: 0x040011D4 RID: 4564
		private bool wrapFieldSpecified;

		// Token: 0x040011D5 RID: 4565
		private ST_HAnchor hAnchorField;

		// Token: 0x040011D6 RID: 4566
		private bool hAnchorFieldSpecified;

		// Token: 0x040011D7 RID: 4567
		private ST_VAnchor vAnchorField;

		// Token: 0x040011D8 RID: 4568
		private bool vAnchorFieldSpecified;

		// Token: 0x040011D9 RID: 4569
		private string xField;

		// Token: 0x040011DA RID: 4570
		private ST_XAlign xAlignField;

		// Token: 0x040011DB RID: 4571
		private bool xAlignFieldSpecified;

		// Token: 0x040011DC RID: 4572
		private string yField;

		// Token: 0x040011DD RID: 4573
		private ST_YAlign yAlignField;

		// Token: 0x040011DE RID: 4574
		private bool yAlignFieldSpecified;

		// Token: 0x040011DF RID: 4575
		private ST_HeightRule hRuleField;

		// Token: 0x040011E0 RID: 4576
		private bool hRuleFieldSpecified;

		// Token: 0x040011E1 RID: 4577
		private ST_OnOff anchorLockField;

		// Token: 0x040011E2 RID: 4578
		private bool anchorLockFieldSpecified;
	}
}
