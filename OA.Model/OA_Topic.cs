using System;

namespace OA.Model
{
	// Token: 0x0200004E RID: 78
	[Serializable]
	public class OA_Topic
	{
		// Token: 0x1700033E RID: 830
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x00005A69 File Offset: 0x00003C69
		// (set) Token: 0x060006C8 RID: 1736 RVA: 0x00005A60 File Offset: 0x00003C60
		public int TopicID
		{
			get
			{
				return this._topicid;
			}
			set
			{
				this._topicid = value;
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x00005A7A File Offset: 0x00003C7A
		// (set) Token: 0x060006CA RID: 1738 RVA: 0x00005A71 File Offset: 0x00003C71
		public string TopicName
		{
			get
			{
				return this._topicname;
			}
			set
			{
				this._topicname = value;
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x00005A8B File Offset: 0x00003C8B
		// (set) Token: 0x060006CC RID: 1740 RVA: 0x00005A82 File Offset: 0x00003C82
		public string TopicNo
		{
			get
			{
				return this._topicno;
			}
			set
			{
				this._topicno = value;
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x00005A9C File Offset: 0x00003C9C
		// (set) Token: 0x060006CE RID: 1742 RVA: 0x00005A93 File Offset: 0x00003C93
		public string Author
		{
			get
			{
				return this._author;
			}
			set
			{
				this._author = value;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x00005AAD File Offset: 0x00003CAD
		// (set) Token: 0x060006D0 RID: 1744 RVA: 0x00005AA4 File Offset: 0x00003CA4
		public string direction
		{
			get
			{
				return this._direction;
			}
			set
			{
				this._direction = value;
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x00005ABE File Offset: 0x00003CBE
		// (set) Token: 0x060006D2 RID: 1746 RVA: 0x00005AB5 File Offset: 0x00003CB5
		public string situation
		{
			get
			{
				return this._situation;
			}
			set
			{
				this._situation = value;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x00005ACF File Offset: 0x00003CCF
		// (set) Token: 0x060006D4 RID: 1748 RVA: 0x00005AC6 File Offset: 0x00003CC6
		public string TopicContent
		{
			get
			{
				return this._topiccontent;
			}
			set
			{
				this._topiccontent = value;
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x00005AE0 File Offset: 0x00003CE0
		// (set) Token: 0x060006D6 RID: 1750 RVA: 0x00005AD7 File Offset: 0x00003CD7
		public string methods
		{
			get
			{
				return this._methods;
			}
			set
			{
				this._methods = value;
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x00005AF1 File Offset: 0x00003CF1
		// (set) Token: 0x060006D8 RID: 1752 RVA: 0x00005AE8 File Offset: 0x00003CE8
		public int? classification
		{
			get
			{
				return this._classification;
			}
			set
			{
				this._classification = value;
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x00005B02 File Offset: 0x00003D02
		// (set) Token: 0x060006DA RID: 1754 RVA: 0x00005AF9 File Offset: 0x00003CF9
		public string Responsible
		{
			get
			{
				return this._responsible;
			}
			set
			{
				this._responsible = value;
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x00005B13 File Offset: 0x00003D13
		// (set) Token: 0x060006DC RID: 1756 RVA: 0x00005B0A File Offset: 0x00003D0A
		public string Responsibleunit
		{
			get
			{
				return this._responsibleunit;
			}
			set
			{
				this._responsibleunit = value;
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x00005B24 File Offset: 0x00003D24
		// (set) Token: 0x060006DE RID: 1758 RVA: 0x00005B1B File Offset: 0x00003D1B
		public string Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x060006E1 RID: 1761 RVA: 0x00005B35 File Offset: 0x00003D35
		// (set) Token: 0x060006E0 RID: 1760 RVA: 0x00005B2C File Offset: 0x00003D2C
		public string results
		{
			get
			{
				return this._results;
			}
			set
			{
				this._results = value;
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x00005B46 File Offset: 0x00003D46
		// (set) Token: 0x060006E2 RID: 1762 RVA: 0x00005B3D File Offset: 0x00003D3D
		public string study
		{
			get
			{
				return this._study;
			}
			set
			{
				this._study = value;
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x060006E5 RID: 1765 RVA: 0x00005B57 File Offset: 0x00003D57
		// (set) Token: 0x060006E4 RID: 1764 RVA: 0x00005B4E File Offset: 0x00003D4E
		public string target
		{
			get
			{
				return this._target;
			}
			set
			{
				this._target = value;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x060006E7 RID: 1767 RVA: 0x00005B68 File Offset: 0x00003D68
		// (set) Token: 0x060006E6 RID: 1766 RVA: 0x00005B5F File Offset: 0x00003D5F
		public string process
		{
			get
			{
				return this._process;
			}
			set
			{
				this._process = value;
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x00005B79 File Offset: 0x00003D79
		// (set) Token: 0x060006E8 RID: 1768 RVA: 0x00005B70 File Offset: 0x00003D70
		public bool IsChecked
		{
			get
			{
				return this._ischecked;
			}
			set
			{
				this._ischecked = value;
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x00005B8A File Offset: 0x00003D8A
		// (set) Token: 0x060006EA RID: 1770 RVA: 0x00005B81 File Offset: 0x00003D81
		public Guid CreateUser
		{
			get
			{
				return this._createuser;
			}
			set
			{
				this._createuser = value;
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x060006ED RID: 1773 RVA: 0x00005B9B File Offset: 0x00003D9B
		// (set) Token: 0x060006EC RID: 1772 RVA: 0x00005B92 File Offset: 0x00003D92
		public DateTime? CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x00005BAC File Offset: 0x00003DAC
		// (set) Token: 0x060006EE RID: 1774 RVA: 0x00005BA3 File Offset: 0x00003DA3
		public bool IsDelete
		{
			get
			{
				return this._isdelete;
			}
			set
			{
				this._isdelete = value;
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x060006F1 RID: 1777 RVA: 0x00005BBD File Offset: 0x00003DBD
		// (set) Token: 0x060006F0 RID: 1776 RVA: 0x00005BB4 File Offset: 0x00003DB4
		public bool IsTop
		{
			get
			{
				return this._istop;
			}
			set
			{
				this._istop = value;
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x00005BCE File Offset: 0x00003DCE
		// (set) Token: 0x060006F2 RID: 1778 RVA: 0x00005BC5 File Offset: 0x00003DC5
		public bool IsPublished
		{
			get
			{
				return this._ispublished;
			}
			set
			{
				this._ispublished = value;
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x00005BDF File Offset: 0x00003DDF
		// (set) Token: 0x060006F4 RID: 1780 RVA: 0x00005BD6 File Offset: 0x00003DD6
		public bool IsPrivate
		{
			get
			{
				return this._isprivate;
			}
			set
			{
				this._isprivate = value;
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x00005BF0 File Offset: 0x00003DF0
		// (set) Token: 0x060006F6 RID: 1782 RVA: 0x00005BE7 File Offset: 0x00003DE7
		public int? ColumnID
		{
			get
			{
				return this._columnid;
			}
			set
			{
				this._columnid = value;
			}
		}

		// Token: 0x0400033E RID: 830
		private int _topicid;

		// Token: 0x0400033F RID: 831
		private string _topicname;

		// Token: 0x04000340 RID: 832
		private string _topicno;

		// Token: 0x04000341 RID: 833
		private string _author;

		// Token: 0x04000342 RID: 834
		private string _direction;

		// Token: 0x04000343 RID: 835
		private string _situation;

		// Token: 0x04000344 RID: 836
		private string _topiccontent;

		// Token: 0x04000345 RID: 837
		private string _methods;

		// Token: 0x04000346 RID: 838
		private int? _classification;

		// Token: 0x04000347 RID: 839
		private string _responsible;

		// Token: 0x04000348 RID: 840
		private string _responsibleunit;

		// Token: 0x04000349 RID: 841
		private string _type;

		// Token: 0x0400034A RID: 842
		private string _results;

		// Token: 0x0400034B RID: 843
		private string _study;

		// Token: 0x0400034C RID: 844
		private string _target;

		// Token: 0x0400034D RID: 845
		private string _process;

		// Token: 0x0400034E RID: 846
		private bool _ischecked;

		// Token: 0x0400034F RID: 847
		private Guid _createuser;

		// Token: 0x04000350 RID: 848
		private DateTime? _createtime;

		// Token: 0x04000351 RID: 849
		private bool _isdelete;

		// Token: 0x04000352 RID: 850
		private bool _istop;

		// Token: 0x04000353 RID: 851
		private bool _ispublished;

		// Token: 0x04000354 RID: 852
		private bool _isprivate;

		// Token: 0x04000355 RID: 853
		private int? _columnid;
	}
}
