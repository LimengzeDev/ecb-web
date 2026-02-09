using System;

namespace YunEdu.Model
{
	// Token: 0x02000082 RID: 130
	[Serializable]
	public class Schools
	{
		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06000E57 RID: 3671 RVA: 0x00009A52 File Offset: 0x00008A52
		// (set) Token: 0x06000E56 RID: 3670 RVA: 0x00009A49 File Offset: 0x00008A49
		public Guid SchoolID
		{
			get
			{
				return this._schoolid;
			}
			set
			{
				this._schoolid = value;
			}
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x06000E59 RID: 3673 RVA: 0x00009A63 File Offset: 0x00008A63
		// (set) Token: 0x06000E58 RID: 3672 RVA: 0x00009A5A File Offset: 0x00008A5A
		public int AreaID
		{
			get
			{
				return this._areaid;
			}
			set
			{
				this._areaid = value;
			}
		}

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06000E5B RID: 3675 RVA: 0x00009A74 File Offset: 0x00008A74
		// (set) Token: 0x06000E5A RID: 3674 RVA: 0x00009A6B File Offset: 0x00008A6B
		public bool IsSchool
		{
			get
			{
				return this._isschool;
			}
			set
			{
				this._isschool = value;
			}
		}

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06000E5D RID: 3677 RVA: 0x00009A85 File Offset: 0x00008A85
		// (set) Token: 0x06000E5C RID: 3676 RVA: 0x00009A7C File Offset: 0x00008A7C
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06000E5F RID: 3679 RVA: 0x00009A96 File Offset: 0x00008A96
		// (set) Token: 0x06000E5E RID: 3678 RVA: 0x00009A8D File Offset: 0x00008A8D
		public string HigherDepartments
		{
			get
			{
				return this._higherdepartments;
			}
			set
			{
				this._higherdepartments = value;
			}
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x00009AA7 File Offset: 0x00008AA7
		// (set) Token: 0x06000E60 RID: 3680 RVA: 0x00009A9E File Offset: 0x00008A9E
		public bool IsDirectlyUnder
		{
			get
			{
				return this._isdirectlyunder;
			}
			set
			{
				this._isdirectlyunder = value;
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06000E63 RID: 3683 RVA: 0x00009AB8 File Offset: 0x00008AB8
		// (set) Token: 0x06000E62 RID: 3682 RVA: 0x00009AAF File Offset: 0x00008AAF
		public string SchoolProperties
		{
			get
			{
				return this._schoolproperties;
			}
			set
			{
				this._schoolproperties = value;
			}
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06000E65 RID: 3685 RVA: 0x00009AC9 File Offset: 0x00008AC9
		// (set) Token: 0x06000E64 RID: 3684 RVA: 0x00009AC0 File Offset: 0x00008AC0
		public string SchoolPeriod
		{
			get
			{
				return this._schoolperiod;
			}
			set
			{
				this._schoolperiod = value;
			}
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06000E67 RID: 3687 RVA: 0x00009ADA File Offset: 0x00008ADA
		// (set) Token: 0x06000E66 RID: 3686 RVA: 0x00009AD1 File Offset: 0x00008AD1
		public string Location
		{
			get
			{
				return this._location;
			}
			set
			{
				this._location = value;
			}
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06000E69 RID: 3689 RVA: 0x00009AEB File Offset: 0x00008AEB
		// (set) Token: 0x06000E68 RID: 3688 RVA: 0x00009AE2 File Offset: 0x00008AE2
		public string Address
		{
			get
			{
				return this._address;
			}
			set
			{
				this._address = value;
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06000E6B RID: 3691 RVA: 0x00009AFC File Offset: 0x00008AFC
		// (set) Token: 0x06000E6A RID: 3690 RVA: 0x00009AF3 File Offset: 0x00008AF3
		public string Postcode
		{
			get
			{
				return this._postcode;
			}
			set
			{
				this._postcode = value;
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06000E6D RID: 3693 RVA: 0x00009B0D File Offset: 0x00008B0D
		// (set) Token: 0x06000E6C RID: 3692 RVA: 0x00009B04 File Offset: 0x00008B04
		public string Phone
		{
			get
			{
				return this._phone;
			}
			set
			{
				this._phone = value;
			}
		}

		// Token: 0x040006FF RID: 1791
		private Guid _schoolid;

		// Token: 0x04000700 RID: 1792
		private int _areaid;

		// Token: 0x04000701 RID: 1793
		private bool _isschool;

		// Token: 0x04000702 RID: 1794
		private string _name;

		// Token: 0x04000703 RID: 1795
		private string _higherdepartments;

		// Token: 0x04000704 RID: 1796
		private bool _isdirectlyunder;

		// Token: 0x04000705 RID: 1797
		private string _schoolproperties;

		// Token: 0x04000706 RID: 1798
		private string _schoolperiod;

		// Token: 0x04000707 RID: 1799
		private string _location;

		// Token: 0x04000708 RID: 1800
		private string _address;

		// Token: 0x04000709 RID: 1801
		private string _postcode;

		// Token: 0x0400070A RID: 1802
		private string _phone;
	}
}
