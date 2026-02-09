using System;

namespace YunEdu.Model
{
	// Token: 0x02000228 RID: 552
	public class ExamScore
	{
		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06001011 RID: 4113 RVA: 0x0014F0C1 File Offset: 0x0014D2C1
		// (set) Token: 0x06001010 RID: 4112 RVA: 0x0014F0B8 File Offset: 0x0014D2B8
		public Guid id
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

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06001013 RID: 4115 RVA: 0x0014F0D2 File Offset: 0x0014D2D2
		// (set) Token: 0x06001012 RID: 4114 RVA: 0x0014F0C9 File Offset: 0x0014D2C9
		public string 年份
		{
			get
			{
				return this._年份;
			}
			set
			{
				this._年份 = value;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06001015 RID: 4117 RVA: 0x0014F0E3 File Offset: 0x0014D2E3
		// (set) Token: 0x06001014 RID: 4116 RVA: 0x0014F0DA File Offset: 0x0014D2DA
		public int? 编号
		{
			get
			{
				return this._编号;
			}
			set
			{
				this._编号 = value;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06001017 RID: 4119 RVA: 0x0014F0F4 File Offset: 0x0014D2F4
		// (set) Token: 0x06001016 RID: 4118 RVA: 0x0014F0EB File Offset: 0x0014D2EB
		public int? 班级
		{
			get
			{
				return this._班级;
			}
			set
			{
				this._班级 = value;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06001019 RID: 4121 RVA: 0x0014F105 File Offset: 0x0014D305
		// (set) Token: 0x06001018 RID: 4120 RVA: 0x0014F0FC File Offset: 0x0014D2FC
		public string 考试类别
		{
			get
			{
				return this._考试类别;
			}
			set
			{
				this._考试类别 = value;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600101B RID: 4123 RVA: 0x0014F116 File Offset: 0x0014D316
		// (set) Token: 0x0600101A RID: 4122 RVA: 0x0014F10D File Offset: 0x0014D30D
		public int? 序号
		{
			get
			{
				return this._序号;
			}
			set
			{
				this._序号 = value;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600101D RID: 4125 RVA: 0x0014F127 File Offset: 0x0014D327
		// (set) Token: 0x0600101C RID: 4124 RVA: 0x0014F11E File Offset: 0x0014D31E
		public string 姓名
		{
			get
			{
				return this._姓名;
			}
			set
			{
				this._姓名 = value;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600101F RID: 4127 RVA: 0x0014F138 File Offset: 0x0014D338
		// (set) Token: 0x0600101E RID: 4126 RVA: 0x0014F12F File Offset: 0x0014D32F
		public string 学校学生类型
		{
			get
			{
				return this._学校学生类型;
			}
			set
			{
				this._学校学生类型 = value;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06001021 RID: 4129 RVA: 0x0014F149 File Offset: 0x0014D349
		// (set) Token: 0x06001020 RID: 4128 RVA: 0x0014F140 File Offset: 0x0014D340
		public string 报考类别
		{
			get
			{
				return this._报考类别;
			}
			set
			{
				this._报考类别 = value;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06001023 RID: 4131 RVA: 0x0014F15A File Offset: 0x0014D35A
		// (set) Token: 0x06001022 RID: 4130 RVA: 0x0014F151 File Offset: 0x0014D351
		public string 考生号无前缀
		{
			get
			{
				return this._考生号无前缀;
			}
			set
			{
				this._考生号无前缀 = value;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06001025 RID: 4133 RVA: 0x0014F16B File Offset: 0x0014D36B
		// (set) Token: 0x06001024 RID: 4132 RVA: 0x0014F162 File Offset: 0x0014D362
		public string 身份证尾号
		{
			get
			{
				return this._身份证尾号;
			}
			set
			{
				this._身份证尾号 = value;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06001027 RID: 4135 RVA: 0x0014F17C File Offset: 0x0014D37C
		// (set) Token: 0x06001026 RID: 4134 RVA: 0x0014F173 File Offset: 0x0014D373
		public decimal? 语文
		{
			get
			{
				return this._语文;
			}
			set
			{
				this._语文 = value;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06001029 RID: 4137 RVA: 0x0014F18D File Offset: 0x0014D38D
		// (set) Token: 0x06001028 RID: 4136 RVA: 0x0014F184 File Offset: 0x0014D384
		public decimal? 数学
		{
			get
			{
				return this._数学;
			}
			set
			{
				this._数学 = value;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600102B RID: 4139 RVA: 0x0014F19E File Offset: 0x0014D39E
		// (set) Token: 0x0600102A RID: 4138 RVA: 0x0014F195 File Offset: 0x0014D395
		public decimal? 外语
		{
			get
			{
				return this._外语;
			}
			set
			{
				this._外语 = value;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600102D RID: 4141 RVA: 0x0014F1AF File Offset: 0x0014D3AF
		// (set) Token: 0x0600102C RID: 4140 RVA: 0x0014F1A6 File Offset: 0x0014D3A6
		public decimal? 综合
		{
			get
			{
				return this._综合;
			}
			set
			{
				this._综合 = value;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600102F RID: 4143 RVA: 0x0014F1C0 File Offset: 0x0014D3C0
		// (set) Token: 0x0600102E RID: 4142 RVA: 0x0014F1B7 File Offset: 0x0014D3B7
		public decimal? 技术
		{
			get
			{
				return this._技术;
			}
			set
			{
				this._技术 = value;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06001031 RID: 4145 RVA: 0x0014F1D1 File Offset: 0x0014D3D1
		// (set) Token: 0x06001030 RID: 4144 RVA: 0x0014F1C8 File Offset: 0x0014D3C8
		public decimal? 本科总分
		{
			get
			{
				return this._本科总分;
			}
			set
			{
				this._本科总分 = value;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06001033 RID: 4147 RVA: 0x0014F1E2 File Offset: 0x0014D3E2
		// (set) Token: 0x06001032 RID: 4146 RVA: 0x0014F1D9 File Offset: 0x0014D3D9
		public decimal? 专科总分
		{
			get
			{
				return this._专科总分;
			}
			set
			{
				this._专科总分 = value;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06001035 RID: 4149 RVA: 0x0014F1F3 File Offset: 0x0014D3F3
		// (set) Token: 0x06001034 RID: 4148 RVA: 0x0014F1EA File Offset: 0x0014D3EA
		public int? 本科排名
		{
			get
			{
				return this._本科排名;
			}
			set
			{
				this._本科排名 = value;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06001037 RID: 4151 RVA: 0x0014F204 File Offset: 0x0014D404
		// (set) Token: 0x06001036 RID: 4150 RVA: 0x0014F1FB File Offset: 0x0014D3FB
		public int? 专科排名
		{
			get
			{
				return this._专科排名;
			}
			set
			{
				this._专科排名 = value;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06001039 RID: 4153 RVA: 0x0014F215 File Offset: 0x0014D415
		// (set) Token: 0x06001038 RID: 4152 RVA: 0x0014F20C File Offset: 0x0014D40C
		public string 学校
		{
			get
			{
				return this._学校;
			}
			set
			{
				this._学校 = value;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600103B RID: 4155 RVA: 0x0014F226 File Offset: 0x0014D426
		// (set) Token: 0x0600103A RID: 4154 RVA: 0x0014F21D File Offset: 0x0014D41D
		public string 考生号有前缀
		{
			get
			{
				return this._考生号有前缀;
			}
			set
			{
				this._考生号有前缀 = value;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600103D RID: 4157 RVA: 0x0014F237 File Offset: 0x0014D437
		// (set) Token: 0x0600103C RID: 4156 RVA: 0x0014F22E File Offset: 0x0014D42E
		public string 准考证号
		{
			get
			{
				return this._准考证号;
			}
			set
			{
				this._准考证号 = value;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600103F RID: 4159 RVA: 0x0014F248 File Offset: 0x0014D448
		// (set) Token: 0x0600103E RID: 4158 RVA: 0x0014F23F File Offset: 0x0014D43F
		public string 排名备注
		{
			get
			{
				return this._排名备注;
			}
			set
			{
				this._排名备注 = value;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06001041 RID: 4161 RVA: 0x0014F259 File Offset: 0x0014D459
		// (set) Token: 0x06001040 RID: 4160 RVA: 0x0014F250 File Offset: 0x0014D450
		public string 录取备注
		{
			get
			{
				return this._录取备注;
			}
			set
			{
				this._录取备注 = value;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x0014F26A File Offset: 0x0014D46A
		// (set) Token: 0x06001042 RID: 4162 RVA: 0x0014F261 File Offset: 0x0014D461
		public string 录取状态
		{
			get
			{
				return this._录取状态;
			}
			set
			{
				this._录取状态 = value;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06001045 RID: 4165 RVA: 0x0014F27B File Offset: 0x0014D47B
		// (set) Token: 0x06001044 RID: 4164 RVA: 0x0014F272 File Offset: 0x0014D472
		public string 计划性质名称
		{
			get
			{
				return this._计划性质名称;
			}
			set
			{
				this._计划性质名称 = value;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06001047 RID: 4167 RVA: 0x0014F28C File Offset: 0x0014D48C
		// (set) Token: 0x06001046 RID: 4166 RVA: 0x0014F283 File Offset: 0x0014D483
		public string 录取专业
		{
			get
			{
				return this._录取专业;
			}
			set
			{
				this._录取专业 = value;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06001049 RID: 4169 RVA: 0x0014F29D File Offset: 0x0014D49D
		// (set) Token: 0x06001048 RID: 4168 RVA: 0x0014F294 File Offset: 0x0014D494
		public string 录取批次
		{
			get
			{
				return this._录取批次;
			}
			set
			{
				this._录取批次 = value;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600104B RID: 4171 RVA: 0x0014F2AE File Offset: 0x0014D4AE
		// (set) Token: 0x0600104A RID: 4170 RVA: 0x0014F2A5 File Offset: 0x0014D4A5
		public string 录取科类
		{
			get
			{
				return this._录取科类;
			}
			set
			{
				this._录取科类 = value;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600104D RID: 4173 RVA: 0x0014F2BF File Offset: 0x0014D4BF
		// (set) Token: 0x0600104C RID: 4172 RVA: 0x0014F2B6 File Offset: 0x0014D4B6
		public DateTime? 录取时间
		{
			get
			{
				return this._录取时间;
			}
			set
			{
				this._录取时间 = value;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600104F RID: 4175 RVA: 0x0014F2D0 File Offset: 0x0014D4D0
		// (set) Token: 0x0600104E RID: 4174 RVA: 0x0014F2C7 File Offset: 0x0014D4C7
		public string 院校代号
		{
			get
			{
				return this._院校代号;
			}
			set
			{
				this._院校代号 = value;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06001051 RID: 4177 RVA: 0x0014F2E1 File Offset: 0x0014D4E1
		// (set) Token: 0x06001050 RID: 4176 RVA: 0x0014F2D8 File Offset: 0x0014D4D8
		public string 录取院校
		{
			get
			{
				return this._录取院校;
			}
			set
			{
				this._录取院校 = value;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06001053 RID: 4179 RVA: 0x0014F2F2 File Offset: 0x0014D4F2
		// (set) Token: 0x06001052 RID: 4178 RVA: 0x0014F2E9 File Offset: 0x0014D4E9
		public int flag
		{
			get
			{
				return this._flag;
			}
			set
			{
				this._flag = value;
			}
		}

		// Token: 0x04001FDA RID: 8154
		private Guid _id;

		// Token: 0x04001FDB RID: 8155
		private string _年份;

		// Token: 0x04001FDC RID: 8156
		private int? _编号;

		// Token: 0x04001FDD RID: 8157
		private int? _班级;

		// Token: 0x04001FDE RID: 8158
		private string _考试类别;

		// Token: 0x04001FDF RID: 8159
		private int? _序号;

		// Token: 0x04001FE0 RID: 8160
		private string _姓名;

		// Token: 0x04001FE1 RID: 8161
		private string _学校学生类型;

		// Token: 0x04001FE2 RID: 8162
		private string _报考类别;

		// Token: 0x04001FE3 RID: 8163
		private string _考生号无前缀;

		// Token: 0x04001FE4 RID: 8164
		private string _身份证尾号;

		// Token: 0x04001FE5 RID: 8165
		private decimal? _语文;

		// Token: 0x04001FE6 RID: 8166
		private decimal? _数学;

		// Token: 0x04001FE7 RID: 8167
		private decimal? _外语;

		// Token: 0x04001FE8 RID: 8168
		private decimal? _综合;

		// Token: 0x04001FE9 RID: 8169
		private decimal? _技术;

		// Token: 0x04001FEA RID: 8170
		private decimal? _本科总分;

		// Token: 0x04001FEB RID: 8171
		private decimal? _专科总分;

		// Token: 0x04001FEC RID: 8172
		private int? _本科排名;

		// Token: 0x04001FED RID: 8173
		private int? _专科排名;

		// Token: 0x04001FEE RID: 8174
		private string _学校;

		// Token: 0x04001FEF RID: 8175
		private string _考生号有前缀;

		// Token: 0x04001FF0 RID: 8176
		private string _准考证号;

		// Token: 0x04001FF1 RID: 8177
		private string _排名备注;

		// Token: 0x04001FF2 RID: 8178
		private string _录取备注;

		// Token: 0x04001FF3 RID: 8179
		private string _录取状态;

		// Token: 0x04001FF4 RID: 8180
		private string _计划性质名称;

		// Token: 0x04001FF5 RID: 8181
		private string _录取专业;

		// Token: 0x04001FF6 RID: 8182
		private string _录取批次;

		// Token: 0x04001FF7 RID: 8183
		private string _录取科类;

		// Token: 0x04001FF8 RID: 8184
		private DateTime? _录取时间;

		// Token: 0x04001FF9 RID: 8185
		private string _院校代号;

		// Token: 0x04001FFA RID: 8186
		private string _录取院校;

		// Token: 0x04001FFB RID: 8187
		private int _flag;
	}
}
