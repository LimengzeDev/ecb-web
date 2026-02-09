using System;
using YunEdu.Common;

namespace YunEdu.Weixin
{
	// Token: 0x0200000F RID: 15
	public enum ReturnCode_QY
	{
		// Token: 0x0400002C RID: 44
		[EnumDescription("请求成功")]
		请求成功,
		// Token: 0x0400002D RID: 45
		[EnumDescription("获取access_token时Secret错误或者access_token无效")]
		获取access_token时Secret错误或者access_token无效 = 40001,
		// Token: 0x0400002E RID: 46
		[EnumDescription("不合法的凭证类型")]
		不合法的凭证类型,
		// Token: 0x0400002F RID: 47
		[EnumDescription("不合法的UserID")]
		不合法的UserID,
		// Token: 0x04000030 RID: 48
		[EnumDescription("不合法的媒体文件类型")]
		不合法的媒体文件类型,
		// Token: 0x04000031 RID: 49
		[EnumDescription("不合法的文件类型")]
		不合法的文件类型,
		// Token: 0x04000032 RID: 50
		[EnumDescription("不合法的文件大小")]
		不合法的文件大小,
		// Token: 0x04000033 RID: 51
		[EnumDescription("不合法的媒体文件id")]
		不合法的媒体文件id,
		// Token: 0x04000034 RID: 52
		[EnumDescription("不合法的消息类型")]
		不合法的消息类型,
		// Token: 0x04000035 RID: 53
		[EnumDescription(" 不合法的corpid ")]
		不合法的corpid = 40013,
		// Token: 0x04000036 RID: 54
		[EnumDescription("不合法的access_token")]
		不合法的access_token,
		// Token: 0x04000037 RID: 55
		[EnumDescription("不合法的菜单类型")]
		不合法的菜单类型,
		// Token: 0x04000038 RID: 56
		[EnumDescription("不合法的按钮个数")]
		不合法的按钮个数,
		// Token: 0x04000039 RID: 57
		[EnumDescription("不合法的按钮类型")]
		不合法的按钮类型,
		// Token: 0x0400003A RID: 58
		[EnumDescription("不合法的按钮名字长度")]
		不合法的按钮名字长度,
		// Token: 0x0400003B RID: 59
		[EnumDescription("不合法的按钮KEY长度")]
		不合法的按钮KEY长度,
		// Token: 0x0400003C RID: 60
		[EnumDescription("不合法的按钮URL长度")]
		不合法的按钮URL长度,
		// Token: 0x0400003D RID: 61
		[EnumDescription("不合法的菜单版本号")]
		不合法的菜单版本号,
		// Token: 0x0400003E RID: 62
		[EnumDescription("不合法的子菜单级数")]
		不合法的子菜单级数,
		// Token: 0x0400003F RID: 63
		[EnumDescription("不合法的子菜单按钮个数")]
		不合法的子菜单按钮个数,
		// Token: 0x04000040 RID: 64
		[EnumDescription("不合法的子菜单按钮类型")]
		不合法的子菜单按钮类型,
		// Token: 0x04000041 RID: 65
		[EnumDescription("不合法的子菜单按钮名字长度")]
		不合法的子菜单按钮名字长度,
		// Token: 0x04000042 RID: 66
		[EnumDescription("不合法的子菜单按钮KEY长度")]
		不合法的子菜单按钮KEY长度,
		// Token: 0x04000043 RID: 67
		[EnumDescription("不合法的子菜单按钮URL长度")]
		不合法的子菜单按钮URL长度,
		// Token: 0x04000044 RID: 68
		[EnumDescription("不合法的自定义菜单使用成员")]
		不合法的自定义菜单使用成员,
		// Token: 0x04000045 RID: 69
		[EnumDescription("不合法的oauth_code")]
		不合法的oauth_code,
		// Token: 0x04000046 RID: 70
		[EnumDescription("不合法的UserID列表")]
		不合法的UserID列表 = 40031,
		// Token: 0x04000047 RID: 71
		[EnumDescription("不合法的UserID列表长度")]
		不合法的UserID列表长度,
		// Token: 0x04000048 RID: 72
		[EnumDescription("不合法的请求字符_不能包含uxxxx格式的字符")]
		不合法的请求字符_不能包含uxxxx格式的字符,
		// Token: 0x04000049 RID: 73
		[EnumDescription("不合法的参数")]
		不合法的参数 = 40035,
		// Token: 0x0400004A RID: 74
		[EnumDescription("template_id不正确")]
		template_id不正确 = 40037,
		// Token: 0x0400004B RID: 75
		[EnumDescription("不合法的请求格式")]
		不合法的请求格式,
		// Token: 0x0400004C RID: 76
		[EnumDescription("不合法的URL长度")]
		不合法的URL长度,
		// Token: 0x0400004D RID: 77
		[EnumDescription("不合法的插件token")]
		不合法的插件token,
		// Token: 0x0400004E RID: 78
		[EnumDescription("不合法的插件id")]
		不合法的插件id,
		// Token: 0x0400004F RID: 79
		[EnumDescription("不合法的插件会话")]
		不合法的插件会话,
		// Token: 0x04000050 RID: 80
		[EnumDescription("url中包含不合法domain")]
		url中包含不合法domain = 40048,
		// Token: 0x04000051 RID: 81
		[EnumDescription("不合法的子菜单url域名")]
		不合法的子菜单url域名 = 40054,
		// Token: 0x04000052 RID: 82
		[EnumDescription("不合法的按钮url域名")]
		不合法的按钮url域名,
		// Token: 0x04000053 RID: 83
		[EnumDescription("不合法的agentid")]
		不合法的agentid,
		// Token: 0x04000054 RID: 84
		[EnumDescription("不合法的callbackurl")]
		不合法的callbackurl,
		// Token: 0x04000055 RID: 85
		[EnumDescription("不合法的红包参数")]
		不合法的红包参数,
		// Token: 0x04000056 RID: 86
		[EnumDescription("不合法的上报地理位置标志位")]
		不合法的上报地理位置标志位,
		// Token: 0x04000057 RID: 87
		[EnumDescription("设置上报地理位置标志位时没有设置callbackurl")]
		设置上报地理位置标志位时没有设置callbackurl,
		// Token: 0x04000058 RID: 88
		[EnumDescription("设置应用头像失败")]
		设置应用头像失败,
		// Token: 0x04000059 RID: 89
		[EnumDescription("不合法的应用模式")]
		不合法的应用模式,
		// Token: 0x0400005A RID: 90
		[EnumDescription("红包参数为空")]
		红包参数为空,
		// Token: 0x0400005B RID: 91
		[EnumDescription("管理组名字已存在")]
		管理组名字已存在,
		// Token: 0x0400005C RID: 92
		[EnumDescription("不合法的管理组名字长度")]
		不合法的管理组名字长度,
		// Token: 0x0400005D RID: 93
		[EnumDescription("不合法的部门列表")]
		不合法的部门列表,
		// Token: 0x0400005E RID: 94
		[EnumDescription("标题长度不合法")]
		标题长度不合法,
		// Token: 0x0400005F RID: 95
		[EnumDescription("不合法的标签ID")]
		不合法的标签ID,
		// Token: 0x04000060 RID: 96
		[EnumDescription("不合法的标签ID列表")]
		不合法的标签ID列表,
		// Token: 0x04000061 RID: 97
		[EnumDescription("列表中所有标签_成员_ID都不合法")]
		列表中所有标签_成员_ID都不合法,
		// Token: 0x04000062 RID: 98
		[EnumDescription("不合法的标签名字_标签名字已经存在")]
		不合法的标签名字_标签名字已经存在,
		// Token: 0x04000063 RID: 99
		[EnumDescription("不合法的标签名字长度")]
		不合法的标签名字长度,
		// Token: 0x04000064 RID: 100
		[EnumDescription("不合法的openid")]
		不合法的openid,
		// Token: 0x04000065 RID: 101
		[EnumDescription("news消息不支持指定为高保密消息")]
		news消息不支持指定为高保密消息,
		// Token: 0x04000066 RID: 102
		[EnumDescription("不合法的预授权码")]
		不合法的预授权码 = 40077,
		// Token: 0x04000067 RID: 103
		[EnumDescription("不合法的临时授权码")]
		不合法的临时授权码,
		// Token: 0x04000068 RID: 104
		[EnumDescription("不合法的授权信息")]
		不合法的授权信息,
		// Token: 0x04000069 RID: 105
		[EnumDescription("不合法的suitesecret")]
		不合法的suitesecret,
		// Token: 0x0400006A RID: 106
		[EnumDescription("不合法的suitetoken")]
		不合法的suitetoken = 40082,
		// Token: 0x0400006B RID: 107
		[EnumDescription("不合法的suiteid")]
		不合法的suiteid,
		// Token: 0x0400006C RID: 108
		[EnumDescription("不合法的永久授权码")]
		不合法的永久授权码,
		// Token: 0x0400006D RID: 109
		[EnumDescription("不合法的suiteticket")]
		不合法的suiteticket,
		// Token: 0x0400006E RID: 110
		[EnumDescription("不合法的第三方应用appid")]
		不合法的第三方应用appid,
		// Token: 0x0400006F RID: 111
		[EnumDescription("缺少access_token参数")]
		缺少access_token参数 = 41001,
		// Token: 0x04000070 RID: 112
		[EnumDescription("缺少corpid参数")]
		缺少corpid参数,
		// Token: 0x04000071 RID: 113
		[EnumDescription("缺少refresh_token参数")]
		缺少refresh_token参数,
		// Token: 0x04000072 RID: 114
		[EnumDescription("缺少secret参数")]
		缺少secret参数,
		// Token: 0x04000073 RID: 115
		[EnumDescription("缺少多媒体文件数据")]
		缺少多媒体文件数据,
		// Token: 0x04000074 RID: 116
		[EnumDescription("缺少media_id参数")]
		缺少media_id参数,
		// Token: 0x04000075 RID: 117
		[EnumDescription("缺少子菜单数据")]
		缺少子菜单数据,
		// Token: 0x04000076 RID: 118
		[EnumDescription("缺少oauthcode")]
		缺少oauthcode,
		// Token: 0x04000077 RID: 119
		[EnumDescription("缺少UserID")]
		缺少UserID,
		// Token: 0x04000078 RID: 120
		[EnumDescription("缺少url")]
		缺少url,
		// Token: 0x04000079 RID: 121
		[EnumDescription("缺少agentid")]
		缺少agentid,
		// Token: 0x0400007A RID: 122
		[EnumDescription("缺少应用头像mediaid")]
		缺少应用头像mediaid,
		// Token: 0x0400007B RID: 123
		[EnumDescription("缺少应用名字")]
		缺少应用名字,
		// Token: 0x0400007C RID: 124
		[EnumDescription("缺少应用描述")]
		缺少应用描述,
		// Token: 0x0400007D RID: 125
		[EnumDescription("缺少Content")]
		缺少Content,
		// Token: 0x0400007E RID: 126
		[EnumDescription("缺少标题")]
		缺少标题,
		// Token: 0x0400007F RID: 127
		[EnumDescription("缺少标签ID")]
		缺少标签ID,
		// Token: 0x04000080 RID: 128
		[EnumDescription("缺少标签名字")]
		缺少标签名字,
		// Token: 0x04000081 RID: 129
		[EnumDescription("缺少suiteid")]
		缺少suiteid = 41021,
		// Token: 0x04000082 RID: 130
		[EnumDescription("缺少suitetoken")]
		缺少suitetoken,
		// Token: 0x04000083 RID: 131
		[EnumDescription("缺少suiteticket")]
		缺少suiteticket,
		// Token: 0x04000084 RID: 132
		[EnumDescription("缺少suitesecret")]
		缺少suitesecret,
		// Token: 0x04000085 RID: 133
		[EnumDescription("缺少永久授权码")]
		缺少永久授权码,
		// Token: 0x04000086 RID: 134
		form_id不正确_或者过期 = 41028,
		// Token: 0x04000087 RID: 135
		form_id已被使用,
		// Token: 0x04000088 RID: 136
		page不正确,
		// Token: 0x04000089 RID: 137
		access_token超时 = 42001,
		// Token: 0x0400008A RID: 138
		refresh_token超时,
		// Token: 0x0400008B RID: 139
		oauth_code超时,
		// Token: 0x0400008C RID: 140
		插件token超时,
		// Token: 0x0400008D RID: 141
		预授权码失效 = 42007,
		// Token: 0x0400008E RID: 142
		临时授权码失效,
		// Token: 0x0400008F RID: 143
		suitetoken失效,
		// Token: 0x04000090 RID: 144
		需要GET请求 = 43001,
		// Token: 0x04000091 RID: 145
		需要POST请求,
		// Token: 0x04000092 RID: 146
		需要HTTPS,
		// Token: 0x04000093 RID: 147
		需要成员已关注,
		// Token: 0x04000094 RID: 148
		需要好友关系,
		// Token: 0x04000095 RID: 149
		需要订阅,
		// Token: 0x04000096 RID: 150
		需要授权,
		// Token: 0x04000097 RID: 151
		需要支付授权,
		// Token: 0x04000098 RID: 152
		需要处于回调模式 = 43010,
		// Token: 0x04000099 RID: 153
		需要企业授权,
		// Token: 0x0400009A RID: 154
		多媒体文件为空 = 44001,
		// Token: 0x0400009B RID: 155
		POST的数据包为空,
		// Token: 0x0400009C RID: 156
		图文消息内容为空,
		// Token: 0x0400009D RID: 157
		文本消息内容为空,
		// Token: 0x0400009E RID: 158
		多媒体文件大小超过限制 = 45001,
		// Token: 0x0400009F RID: 159
		消息内容超过限制,
		// Token: 0x040000A0 RID: 160
		标题字段超过限制,
		// Token: 0x040000A1 RID: 161
		描述字段超过限制,
		// Token: 0x040000A2 RID: 162
		链接字段超过限制,
		// Token: 0x040000A3 RID: 163
		图片链接字段超过限制,
		// Token: 0x040000A4 RID: 164
		语音播放时间超过限制,
		// Token: 0x040000A5 RID: 165
		图文消息超过限制,
		// Token: 0x040000A6 RID: 166
		接口调用超过限制,
		// Token: 0x040000A7 RID: 167
		创建菜单个数超过限制,
		// Token: 0x040000A8 RID: 168
		回复时间超过限制 = 45015,
		// Token: 0x040000A9 RID: 169
		系统分组不允许修改,
		// Token: 0x040000AA RID: 170
		分组名字过长,
		// Token: 0x040000AB RID: 171
		分组数量超过上限,
		// Token: 0x040000AC RID: 172
		账号数量超过上限 = 45024,
		// Token: 0x040000AD RID: 173
		mpnews消息每天只能发送100次 = 45027,
		// Token: 0x040000AE RID: 174
		不存在媒体数据 = 46001,
		// Token: 0x040000AF RID: 175
		不存在的菜单版本,
		// Token: 0x040000B0 RID: 176
		不存在的菜单数据,
		// Token: 0x040000B1 RID: 177
		不存在的成员,
		// Token: 0x040000B2 RID: 178
		解析JSONXML内容错误 = 47001,
		// Token: 0x040000B3 RID: 179
		Api未授权 = 48001,
		// Token: 0x040000B4 RID: 180
		Api禁用,
		// Token: 0x040000B5 RID: 181
		suitetoken无效,
		// Token: 0x040000B6 RID: 182
		授权关系无效,
		// Token: 0x040000B7 RID: 183
		redirect_uri未授权 = 50001,
		// Token: 0x040000B8 RID: 184
		成员不在权限范围,
		// Token: 0x040000B9 RID: 185
		应用已停用,
		// Token: 0x040000BA RID: 186
		成员状态不正确需要成员为企业验证中状态,
		// Token: 0x040000BB RID: 187
		企业已禁用,
		// Token: 0x040000BC RID: 188
		部门长度不符合限制 = 60001,
		// Token: 0x040000BD RID: 189
		部门层级深度超过限制,
		// Token: 0x040000BE RID: 190
		部门不存在,
		// Token: 0x040000BF RID: 191
		父亲部门不存在,
		// Token: 0x040000C0 RID: 192
		不允许删除有成员的部门,
		// Token: 0x040000C1 RID: 193
		不允许删除有子部门的部门,
		// Token: 0x040000C2 RID: 194
		不允许删除根部门,
		// Token: 0x040000C3 RID: 195
		部门名称已存在,
		// Token: 0x040000C4 RID: 196
		部门名称含有非法字符,
		// Token: 0x040000C5 RID: 197
		部门存在循环关系,
		// Token: 0x040000C6 RID: 198
		管理员权限不足_user_department_agent_无权限,
		// Token: 0x040000C7 RID: 199
		不允许删除默认应用,
		// Token: 0x040000C8 RID: 200
		不允许关闭应用,
		// Token: 0x040000C9 RID: 201
		不允许开启应用,
		// Token: 0x040000CA RID: 202
		不允许修改默认应用可见范围,
		// Token: 0x040000CB RID: 203
		不允许删除存在成员的标签,
		// Token: 0x040000CC RID: 204
		不允许设置企业,
		// Token: 0x040000CD RID: 205
		不允许设置应用地理位置上报开关 = 60019,
		// Token: 0x040000CE RID: 206
		访问ip不在白名单之中,
		// Token: 0x040000CF RID: 207
		应用已授权予第三方不允许通过分级管理员修改菜单 = 60023,
		// Token: 0x040000D0 RID: 208
		UserID已存在 = 60102,
		// Token: 0x040000D1 RID: 209
		手机号码不合法,
		// Token: 0x040000D2 RID: 210
		手机号码已存在,
		// Token: 0x040000D3 RID: 211
		邮箱不合法,
		// Token: 0x040000D4 RID: 212
		邮箱已存在,
		// Token: 0x040000D5 RID: 213
		微信号不合法,
		// Token: 0x040000D6 RID: 214
		微信号已存在,
		// Token: 0x040000D7 RID: 215
		QQ号已存在,
		// Token: 0x040000D8 RID: 216
		部门个数超出限制,
		// Token: 0x040000D9 RID: 217
		UserID不存在,
		// Token: 0x040000DA RID: 218
		成员姓名不合法,
		// Token: 0x040000DB RID: 219
		身份认证信息_微信号_手机_邮箱_不能同时为空,
		// Token: 0x040000DC RID: 220
		性别不合法,
		// Token: 0x040000DD RID: 221
		已关注成员微信不能修改,
		// Token: 0x040000DE RID: 222
		扩展属性已存在,
		// Token: 0x040000DF RID: 223
		成员无有效邀请字段_微信_邮箱_手机号 = 60118,
		// Token: 0x040000E0 RID: 224
		成员已关注,
		// Token: 0x040000E1 RID: 225
		成员已禁用,
		// Token: 0x040000E2 RID: 226
		找不到该成员,
		// Token: 0x040000E3 RID: 227
		邮箱已被外部管理员使用,
		// Token: 0x040000E4 RID: 228
		无效的部门id,
		// Token: 0x040000E5 RID: 229
		无效的父部门id,
		// Token: 0x040000E6 RID: 230
		部门名字长度超过限制,
		// Token: 0x040000E7 RID: 231
		创建部门失败,
		// Token: 0x040000E8 RID: 232
		缺少部门id,
		// Token: 0x040000E9 RID: 233
		字段不合法可能存在主键冲突或者格式错误,
		// Token: 0x040000EA RID: 234
		可信域名没有IPC备案后续将不能在该域名下正常使用jssdk = 80001,
		// Token: 0x040000EB RID: 235
		发送消息或者邀请的参数全部为空或者全部不合法 = 82001,
		// Token: 0x040000EC RID: 236
		不合法的PartyID列表长度,
		// Token: 0x040000ED RID: 237
		不合法的TagID列表长度
	}
}
