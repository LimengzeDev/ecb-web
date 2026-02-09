using System;

namespace WXZB.Model
{
	// Token: 0x02000009 RID: 9
	[Serializable]
	public class ZB_DeviceInfo
	{
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00002A50 File Offset: 0x00000C50
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00002A43 File Offset: 0x00000C43
		public Guid Id
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00002A74 File Offset: 0x00000C74
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00002A68 File Offset: 0x00000C68
		public string DeviceCode
		{
			get
			{
				return this._devicecode;
			}
			set
			{
				this._devicecode = value;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00002A98 File Offset: 0x00000C98
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00002A8C File Offset: 0x00000C8C
		public string DeviceName
		{
			get
			{
				return this._devicename;
			}
			set
			{
				this._devicename = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00002ABC File Offset: 0x00000CBC
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00002AB0 File Offset: 0x00000CB0
		public int? ModelId
		{
			get
			{
				return this._modelid;
			}
			set
			{
				this._modelid = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00002AE0 File Offset: 0x00000CE0
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00002AD4 File Offset: 0x00000CD4
		public int? TypeId
		{
			get
			{
				return this._typeid;
			}
			set
			{
				this._typeid = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00002B04 File Offset: 0x00000D04
		// (set) Token: 0x0600009D RID: 157 RVA: 0x00002AF8 File Offset: 0x00000CF8
		public string ColumnPath
		{
			get
			{
				return this._columnpath;
			}
			set
			{
				this._columnpath = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00002B28 File Offset: 0x00000D28
		// (set) Token: 0x0600009F RID: 159 RVA: 0x00002B1C File Offset: 0x00000D1C
		public int? ColumnId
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

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00002B4C File Offset: 0x00000D4C
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x00002B40 File Offset: 0x00000D40
		public int? SiteId
		{
			get
			{
				return this._siteid;
			}
			set
			{
				this._siteid = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00002B70 File Offset: 0x00000D70
		// (set) Token: 0x060000A3 RID: 163 RVA: 0x00002B64 File Offset: 0x00000D64
		public string SitePath
		{
			get
			{
				return this._sitepath;
			}
			set
			{
				this._sitepath = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x00002B94 File Offset: 0x00000D94
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x00002B88 File Offset: 0x00000D88
		public DateTime? EquipTime
		{
			get
			{
				return this._equiptime;
			}
			set
			{
				this._equiptime = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00002BB8 File Offset: 0x00000DB8
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x00002BAC File Offset: 0x00000DAC
		public DateTime? GuaranteePeriod
		{
			get
			{
				return this._guaranteeperiod;
			}
			set
			{
				this._guaranteeperiod = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00002BDC File Offset: 0x00000DDC
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x00002BD0 File Offset: 0x00000DD0
		public int? GuaranteeMonth
		{
			get
			{
				return this._guaranteemonth;
			}
			set
			{
				this._guaranteemonth = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00002C00 File Offset: 0x00000E00
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00002BF4 File Offset: 0x00000DF4
		public int? DeviceState
		{
			get
			{
				return this._devicestate;
			}
			set
			{
				this._devicestate = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00002C24 File Offset: 0x00000E24
		// (set) Token: 0x060000AD RID: 173 RVA: 0x00002C18 File Offset: 0x00000E18
		public int? MaintenanceNum
		{
			get
			{
				return this._maintenancenum;
			}
			set
			{
				this._maintenancenum = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x00002C48 File Offset: 0x00000E48
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00002C3C File Offset: 0x00000E3C
		public string QRCode
		{
			get
			{
				return this._qrcode;
			}
			set
			{
				this._qrcode = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00002C6C File Offset: 0x00000E6C
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00002C60 File Offset: 0x00000E60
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

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00002C90 File Offset: 0x00000E90
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x00002C84 File Offset: 0x00000E84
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

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00002CB4 File Offset: 0x00000EB4
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x00002CA8 File Offset: 0x00000EA8
		public decimal? DevicePrice
		{
			get
			{
				return this._deviceprice;
			}
			set
			{
				this._deviceprice = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00002CD8 File Offset: 0x00000ED8
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x00002CCC File Offset: 0x00000ECC
		public DateTime? BaoFeiTime
		{
			get
			{
				return this._baofeitime;
			}
			set
			{
				this._baofeitime = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00002CFC File Offset: 0x00000EFC
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00002CF0 File Offset: 0x00000EF0
		public string BaoFeiReason
		{
			get
			{
				return this._baofeireason;
			}
			set
			{
				this._baofeireason = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00002D20 File Offset: 0x00000F20
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00002D14 File Offset: 0x00000F14
		public Guid MarkBaoFeiUser
		{
			get
			{
				return this._markbaofeiuser;
			}
			set
			{
				this._markbaofeiuser = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00002D44 File Offset: 0x00000F44
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00002D38 File Offset: 0x00000F38
		public string MoneyPlace
		{
			get
			{
				return this._moneyplace;
			}
			set
			{
				this._moneyplace = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00002D68 File Offset: 0x00000F68
		// (set) Token: 0x060000BF RID: 191 RVA: 0x00002D5C File Offset: 0x00000F5C
		public bool? IsBfPass
		{
			get
			{
				return this._isbfpass;
			}
			set
			{
				this._isbfpass = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00002D8C File Offset: 0x00000F8C
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00002D80 File Offset: 0x00000F80
		public string IsBfPassReason
		{
			get
			{
				return this._isbfpassreason;
			}
			set
			{
				this._isbfpassreason = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00002DB0 File Offset: 0x00000FB0
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00002DA4 File Offset: 0x00000FA4
		public Guid AllocationId
		{
			get
			{
				return this._allocationid;
			}
			set
			{
				this._allocationid = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00002DC8 File Offset: 0x00000FC8
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00002DE0 File Offset: 0x00000FE0
		public string AssignNo
		{
			get
			{
				return this._assignNo;
			}
			set
			{
				this._assignNo = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00002DF4 File Offset: 0x00000FF4
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00002DEA File Offset: 0x00000FEA
		public Guid ProjectId
		{
			get
			{
				return this._projectid;
			}
			set
			{
				this._projectid = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00002E18 File Offset: 0x00001018
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00002E0C File Offset: 0x0000100C
		public bool IsSubmitCountry
		{
			get
			{
				return this._issubmitcountry;
			}
			set
			{
				this._issubmitcountry = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00002E3C File Offset: 0x0000103C
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00002E30 File Offset: 0x00001030
		public string WLStatus
		{
			get
			{
				return this._wlstatus;
			}
			set
			{
				this._wlstatus = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00002E60 File Offset: 0x00001060
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00002E54 File Offset: 0x00001054
		public string EquipNo
		{
			get
			{
				return this._equipno;
			}
			set
			{
				this._equipno = value;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00002E84 File Offset: 0x00001084
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00002E78 File Offset: 0x00001078
		public string QRCodeNo
		{
			get
			{
				return this._qrcodeno;
			}
			set
			{
				this._qrcodeno = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00002EA8 File Offset: 0x000010A8
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00002E9C File Offset: 0x0000109C
		public Guid Owner
		{
			get
			{
				return this._owner;
			}
			set
			{
				this._owner = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00002ECC File Offset: 0x000010CC
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x00002EC0 File Offset: 0x000010C0
		public DateTime? AssignDate
		{
			get
			{
				return this._assigndate;
			}
			set
			{
				this._assigndate = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00002EF0 File Offset: 0x000010F0
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00002EE4 File Offset: 0x000010E4
		public string Supplier
		{
			get
			{
				return this._supplier;
			}
			set
			{
				this._supplier = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00002F14 File Offset: 0x00001114
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x00002F08 File Offset: 0x00001108
		public Guid WaitStorageCreator
		{
			get
			{
				return this._waitstoragecreator;
			}
			set
			{
				this._waitstoragecreator = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00002F38 File Offset: 0x00001138
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x00002F2C File Offset: 0x0000112C
		public DateTime? WaitStorageDate
		{
			get
			{
				return this._waitstoragedate;
			}
			set
			{
				this._waitstoragedate = value;
			}
		}

		// Token: 0x04000046 RID: 70
		private Guid _id;

		// Token: 0x04000047 RID: 71
		private string _devicecode;

		// Token: 0x04000048 RID: 72
		private string _devicename;

		// Token: 0x04000049 RID: 73
		private int? _modelid;

		// Token: 0x0400004A RID: 74
		private int? _typeid;

		// Token: 0x0400004B RID: 75
		private string _columnpath;

		// Token: 0x0400004C RID: 76
		private int? _columnid;

		// Token: 0x0400004D RID: 77
		private int? _siteid;

		// Token: 0x0400004E RID: 78
		private string _sitepath;

		// Token: 0x0400004F RID: 79
		private DateTime? _equiptime;

		// Token: 0x04000050 RID: 80
		private DateTime? _guaranteeperiod;

		// Token: 0x04000051 RID: 81
		private int? _guaranteemonth;

		// Token: 0x04000052 RID: 82
		private int? _devicestate;

		// Token: 0x04000053 RID: 83
		private int? _maintenancenum;

		// Token: 0x04000054 RID: 84
		private string _qrcode;

		// Token: 0x04000055 RID: 85
		private DateTime? _createtime;

		// Token: 0x04000056 RID: 86
		private Guid _createuser;

		// Token: 0x04000057 RID: 87
		private decimal? _deviceprice;

		// Token: 0x04000058 RID: 88
		private DateTime? _baofeitime;

		// Token: 0x04000059 RID: 89
		private string _baofeireason;

		// Token: 0x0400005A RID: 90
		private Guid _markbaofeiuser;

		// Token: 0x0400005B RID: 91
		private string _moneyplace;

		// Token: 0x0400005C RID: 92
		private bool? _isbfpass;

		// Token: 0x0400005D RID: 93
		private string _isbfpassreason;

		// Token: 0x0400005E RID: 94
		private Guid _allocationid;

		// Token: 0x0400005F RID: 95
		private Guid _projectid;

		// Token: 0x04000060 RID: 96
		private bool _issubmitcountry;

		// Token: 0x04000061 RID: 97
		private string _wlstatus;

		// Token: 0x04000062 RID: 98
		private string _equipno;

		// Token: 0x04000063 RID: 99
		private string _qrcodeno;

		// Token: 0x04000064 RID: 100
		private Guid _owner;

		// Token: 0x04000065 RID: 101
		private DateTime? _assigndate;

		// Token: 0x04000066 RID: 102
		private string _supplier;

		// Token: 0x04000067 RID: 103
		private Guid _waitstoragecreator;

		// Token: 0x04000068 RID: 104
		private DateTime? _waitstoragedate;

		// Token: 0x04000069 RID: 105
		private string _assignNo;
	}
}
