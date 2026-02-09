using System;

namespace XSBD.Model
{
	// Token: 0x02000009 RID: 9
	[Serializable]
	public class GK_ExamScore
	{
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00002C88 File Offset: 0x00000E88
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00002C7B File Offset: 0x00000E7B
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

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00002CAC File Offset: 0x00000EAC
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x00002CA0 File Offset: 0x00000EA0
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

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00002CD0 File Offset: 0x00000ED0
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x00002CC4 File Offset: 0x00000EC4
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

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00002CF4 File Offset: 0x00000EF4
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x00002CE8 File Offset: 0x00000EE8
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

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00002D18 File Offset: 0x00000F18
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00002D0C File Offset: 0x00000F0C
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

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00002D3C File Offset: 0x00000F3C
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00002D30 File Offset: 0x00000F30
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

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00002D60 File Offset: 0x00000F60
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00002D54 File Offset: 0x00000F54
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

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00002D84 File Offset: 0x00000F84
		// (set) Token: 0x060000BF RID: 191 RVA: 0x00002D78 File Offset: 0x00000F78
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

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00002DA8 File Offset: 0x00000FA8
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00002D9C File Offset: 0x00000F9C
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

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00002DCC File Offset: 0x00000FCC
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00002DC0 File Offset: 0x00000FC0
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

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00002DF0 File Offset: 0x00000FF0
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00002DE4 File Offset: 0x00000FE4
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

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00002E14 File Offset: 0x00001014
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00002E08 File Offset: 0x00001008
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

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00002E38 File Offset: 0x00001038
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00002E2C File Offset: 0x0000102C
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

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00002E5C File Offset: 0x0000105C
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00002E50 File Offset: 0x00001050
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

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00002E80 File Offset: 0x00001080
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00002E74 File Offset: 0x00001074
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

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00002EA4 File Offset: 0x000010A4
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00002E98 File Offset: 0x00001098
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

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00002EC8 File Offset: 0x000010C8
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00002EBC File Offset: 0x000010BC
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

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00002EEC File Offset: 0x000010EC
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x00002EE0 File Offset: 0x000010E0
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

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00002F10 File Offset: 0x00001110
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00002F04 File Offset: 0x00001104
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

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00002F34 File Offset: 0x00001134
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x00002F28 File Offset: 0x00001128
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

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00002F58 File Offset: 0x00001158
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x00002F4C File Offset: 0x0000114C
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

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00002F7C File Offset: 0x0000117C
		// (set) Token: 0x060000DB RID: 219 RVA: 0x00002F70 File Offset: 0x00001170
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

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00002FA0 File Offset: 0x000011A0
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00002F94 File Offset: 0x00001194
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

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00002FC4 File Offset: 0x000011C4
		// (set) Token: 0x060000DF RID: 223 RVA: 0x00002FB8 File Offset: 0x000011B8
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

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00002FE8 File Offset: 0x000011E8
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x00002FDC File Offset: 0x000011DC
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

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x0000300C File Offset: 0x0000120C
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x00003000 File Offset: 0x00001200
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

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00003030 File Offset: 0x00001230
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x00003024 File Offset: 0x00001224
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

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00003054 File Offset: 0x00001254
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x00003048 File Offset: 0x00001248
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

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00003078 File Offset: 0x00001278
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x0000306C File Offset: 0x0000126C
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

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000EC RID: 236 RVA: 0x0000309C File Offset: 0x0000129C
		// (set) Token: 0x060000EB RID: 235 RVA: 0x00003090 File Offset: 0x00001290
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

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000EE RID: 238 RVA: 0x000030C0 File Offset: 0x000012C0
		// (set) Token: 0x060000ED RID: 237 RVA: 0x000030B4 File Offset: 0x000012B4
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

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x000030E4 File Offset: 0x000012E4
		// (set) Token: 0x060000EF RID: 239 RVA: 0x000030D8 File Offset: 0x000012D8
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

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00003108 File Offset: 0x00001308
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x000030FC File Offset: 0x000012FC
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

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x0000312C File Offset: 0x0000132C
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x00003120 File Offset: 0x00001320
		public int? flag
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

		// Token: 0x0400005B RID: 91
		private Guid _id;

		// Token: 0x0400005C RID: 92
		private string _年份;

		// Token: 0x0400005D RID: 93
		private int? _编号;

		// Token: 0x0400005E RID: 94
		private int? _班级;

		// Token: 0x0400005F RID: 95
		private string _考试类别;

		// Token: 0x04000060 RID: 96
		private int? _序号;

		// Token: 0x04000061 RID: 97
		private string _姓名;

		// Token: 0x04000062 RID: 98
		private string _学校学生类型;

		// Token: 0x04000063 RID: 99
		private string _报考类别;

		// Token: 0x04000064 RID: 100
		private string _考生号无前缀;

		// Token: 0x04000065 RID: 101
		private string _身份证尾号;

		// Token: 0x04000066 RID: 102
		private decimal? _语文;

		// Token: 0x04000067 RID: 103
		private decimal? _数学;

		// Token: 0x04000068 RID: 104
		private decimal? _外语;

		// Token: 0x04000069 RID: 105
		private decimal? _综合;

		// Token: 0x0400006A RID: 106
		private decimal? _技术;

		// Token: 0x0400006B RID: 107
		private decimal? _本科总分;

		// Token: 0x0400006C RID: 108
		private decimal? _专科总分;

		// Token: 0x0400006D RID: 109
		private int? _本科排名;

		// Token: 0x0400006E RID: 110
		private int? _专科排名;

		// Token: 0x0400006F RID: 111
		private string _学校;

		// Token: 0x04000070 RID: 112
		private string _考生号有前缀;

		// Token: 0x04000071 RID: 113
		private string _准考证号;

		// Token: 0x04000072 RID: 114
		private string _排名备注;

		// Token: 0x04000073 RID: 115
		private string _录取备注;

		// Token: 0x04000074 RID: 116
		private string _录取状态;

		// Token: 0x04000075 RID: 117
		private string _计划性质名称;

		// Token: 0x04000076 RID: 118
		private string _录取专业;

		// Token: 0x04000077 RID: 119
		private string _录取批次;

		// Token: 0x04000078 RID: 120
		private string _录取科类;

		// Token: 0x04000079 RID: 121
		private DateTime? _录取时间;

		// Token: 0x0400007A RID: 122
		private string _院校代号;

		// Token: 0x0400007B RID: 123
		private string _录取院校;

		// Token: 0x0400007C RID: 124
		private int? _flag;
	}
}
