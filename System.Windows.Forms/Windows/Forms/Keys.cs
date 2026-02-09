using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x020002A6 RID: 678
	[Flags]
	[TypeConverter(typeof(KeysConverter))]
	[Editor("System.Windows.Forms.Design.ShortcutKeysEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	[ComVisible(true)]
	public enum Keys
	{
		// Token: 0x04001088 RID: 4232
		KeyCode = 65535,
		// Token: 0x04001089 RID: 4233
		Modifiers = -65536,
		// Token: 0x0400108A RID: 4234
		None = 0,
		// Token: 0x0400108B RID: 4235
		LButton = 1,
		// Token: 0x0400108C RID: 4236
		RButton = 2,
		// Token: 0x0400108D RID: 4237
		Cancel = 3,
		// Token: 0x0400108E RID: 4238
		MButton = 4,
		// Token: 0x0400108F RID: 4239
		XButton1 = 5,
		// Token: 0x04001090 RID: 4240
		XButton2 = 6,
		// Token: 0x04001091 RID: 4241
		Back = 8,
		// Token: 0x04001092 RID: 4242
		Tab = 9,
		// Token: 0x04001093 RID: 4243
		LineFeed = 10,
		// Token: 0x04001094 RID: 4244
		Clear = 12,
		// Token: 0x04001095 RID: 4245
		Return = 13,
		// Token: 0x04001096 RID: 4246
		Enter = 13,
		// Token: 0x04001097 RID: 4247
		ShiftKey = 16,
		// Token: 0x04001098 RID: 4248
		ControlKey = 17,
		// Token: 0x04001099 RID: 4249
		Menu = 18,
		// Token: 0x0400109A RID: 4250
		Pause = 19,
		// Token: 0x0400109B RID: 4251
		Capital = 20,
		// Token: 0x0400109C RID: 4252
		CapsLock = 20,
		// Token: 0x0400109D RID: 4253
		KanaMode = 21,
		// Token: 0x0400109E RID: 4254
		HanguelMode = 21,
		// Token: 0x0400109F RID: 4255
		HangulMode = 21,
		// Token: 0x040010A0 RID: 4256
		JunjaMode = 23,
		// Token: 0x040010A1 RID: 4257
		FinalMode = 24,
		// Token: 0x040010A2 RID: 4258
		HanjaMode = 25,
		// Token: 0x040010A3 RID: 4259
		KanjiMode = 25,
		// Token: 0x040010A4 RID: 4260
		Escape = 27,
		// Token: 0x040010A5 RID: 4261
		IMEConvert = 28,
		// Token: 0x040010A6 RID: 4262
		IMENonconvert = 29,
		// Token: 0x040010A7 RID: 4263
		IMEAccept = 30,
		// Token: 0x040010A8 RID: 4264
		IMEAceept = 30,
		// Token: 0x040010A9 RID: 4265
		IMEModeChange = 31,
		// Token: 0x040010AA RID: 4266
		Space = 32,
		// Token: 0x040010AB RID: 4267
		Prior = 33,
		// Token: 0x040010AC RID: 4268
		PageUp = 33,
		// Token: 0x040010AD RID: 4269
		Next = 34,
		// Token: 0x040010AE RID: 4270
		PageDown = 34,
		// Token: 0x040010AF RID: 4271
		End = 35,
		// Token: 0x040010B0 RID: 4272
		Home = 36,
		// Token: 0x040010B1 RID: 4273
		Left = 37,
		// Token: 0x040010B2 RID: 4274
		Up = 38,
		// Token: 0x040010B3 RID: 4275
		Right = 39,
		// Token: 0x040010B4 RID: 4276
		Down = 40,
		// Token: 0x040010B5 RID: 4277
		Select = 41,
		// Token: 0x040010B6 RID: 4278
		Print = 42,
		// Token: 0x040010B7 RID: 4279
		Execute = 43,
		// Token: 0x040010B8 RID: 4280
		Snapshot = 44,
		// Token: 0x040010B9 RID: 4281
		PrintScreen = 44,
		// Token: 0x040010BA RID: 4282
		Insert = 45,
		// Token: 0x040010BB RID: 4283
		Delete = 46,
		// Token: 0x040010BC RID: 4284
		Help = 47,
		// Token: 0x040010BD RID: 4285
		D0 = 48,
		// Token: 0x040010BE RID: 4286
		D1 = 49,
		// Token: 0x040010BF RID: 4287
		D2 = 50,
		// Token: 0x040010C0 RID: 4288
		D3 = 51,
		// Token: 0x040010C1 RID: 4289
		D4 = 52,
		// Token: 0x040010C2 RID: 4290
		D5 = 53,
		// Token: 0x040010C3 RID: 4291
		D6 = 54,
		// Token: 0x040010C4 RID: 4292
		D7 = 55,
		// Token: 0x040010C5 RID: 4293
		D8 = 56,
		// Token: 0x040010C6 RID: 4294
		D9 = 57,
		// Token: 0x040010C7 RID: 4295
		A = 65,
		// Token: 0x040010C8 RID: 4296
		B = 66,
		// Token: 0x040010C9 RID: 4297
		C = 67,
		// Token: 0x040010CA RID: 4298
		D = 68,
		// Token: 0x040010CB RID: 4299
		E = 69,
		// Token: 0x040010CC RID: 4300
		F = 70,
		// Token: 0x040010CD RID: 4301
		G = 71,
		// Token: 0x040010CE RID: 4302
		H = 72,
		// Token: 0x040010CF RID: 4303
		I = 73,
		// Token: 0x040010D0 RID: 4304
		J = 74,
		// Token: 0x040010D1 RID: 4305
		K = 75,
		// Token: 0x040010D2 RID: 4306
		L = 76,
		// Token: 0x040010D3 RID: 4307
		M = 77,
		// Token: 0x040010D4 RID: 4308
		N = 78,
		// Token: 0x040010D5 RID: 4309
		O = 79,
		// Token: 0x040010D6 RID: 4310
		P = 80,
		// Token: 0x040010D7 RID: 4311
		Q = 81,
		// Token: 0x040010D8 RID: 4312
		R = 82,
		// Token: 0x040010D9 RID: 4313
		S = 83,
		// Token: 0x040010DA RID: 4314
		T = 84,
		// Token: 0x040010DB RID: 4315
		U = 85,
		// Token: 0x040010DC RID: 4316
		V = 86,
		// Token: 0x040010DD RID: 4317
		W = 87,
		// Token: 0x040010DE RID: 4318
		X = 88,
		// Token: 0x040010DF RID: 4319
		Y = 89,
		// Token: 0x040010E0 RID: 4320
		Z = 90,
		// Token: 0x040010E1 RID: 4321
		LWin = 91,
		// Token: 0x040010E2 RID: 4322
		RWin = 92,
		// Token: 0x040010E3 RID: 4323
		Apps = 93,
		// Token: 0x040010E4 RID: 4324
		Sleep = 95,
		// Token: 0x040010E5 RID: 4325
		NumPad0 = 96,
		// Token: 0x040010E6 RID: 4326
		NumPad1 = 97,
		// Token: 0x040010E7 RID: 4327
		NumPad2 = 98,
		// Token: 0x040010E8 RID: 4328
		NumPad3 = 99,
		// Token: 0x040010E9 RID: 4329
		NumPad4 = 100,
		// Token: 0x040010EA RID: 4330
		NumPad5 = 101,
		// Token: 0x040010EB RID: 4331
		NumPad6 = 102,
		// Token: 0x040010EC RID: 4332
		NumPad7 = 103,
		// Token: 0x040010ED RID: 4333
		NumPad8 = 104,
		// Token: 0x040010EE RID: 4334
		NumPad9 = 105,
		// Token: 0x040010EF RID: 4335
		Multiply = 106,
		// Token: 0x040010F0 RID: 4336
		Add = 107,
		// Token: 0x040010F1 RID: 4337
		Separator = 108,
		// Token: 0x040010F2 RID: 4338
		Subtract = 109,
		// Token: 0x040010F3 RID: 4339
		Decimal = 110,
		// Token: 0x040010F4 RID: 4340
		Divide = 111,
		// Token: 0x040010F5 RID: 4341
		F1 = 112,
		// Token: 0x040010F6 RID: 4342
		F2 = 113,
		// Token: 0x040010F7 RID: 4343
		F3 = 114,
		// Token: 0x040010F8 RID: 4344
		F4 = 115,
		// Token: 0x040010F9 RID: 4345
		F5 = 116,
		// Token: 0x040010FA RID: 4346
		F6 = 117,
		// Token: 0x040010FB RID: 4347
		F7 = 118,
		// Token: 0x040010FC RID: 4348
		F8 = 119,
		// Token: 0x040010FD RID: 4349
		F9 = 120,
		// Token: 0x040010FE RID: 4350
		F10 = 121,
		// Token: 0x040010FF RID: 4351
		F11 = 122,
		// Token: 0x04001100 RID: 4352
		F12 = 123,
		// Token: 0x04001101 RID: 4353
		F13 = 124,
		// Token: 0x04001102 RID: 4354
		F14 = 125,
		// Token: 0x04001103 RID: 4355
		F15 = 126,
		// Token: 0x04001104 RID: 4356
		F16 = 127,
		// Token: 0x04001105 RID: 4357
		F17 = 128,
		// Token: 0x04001106 RID: 4358
		F18 = 129,
		// Token: 0x04001107 RID: 4359
		F19 = 130,
		// Token: 0x04001108 RID: 4360
		F20 = 131,
		// Token: 0x04001109 RID: 4361
		F21 = 132,
		// Token: 0x0400110A RID: 4362
		F22 = 133,
		// Token: 0x0400110B RID: 4363
		F23 = 134,
		// Token: 0x0400110C RID: 4364
		F24 = 135,
		// Token: 0x0400110D RID: 4365
		NumLock = 144,
		// Token: 0x0400110E RID: 4366
		Scroll = 145,
		// Token: 0x0400110F RID: 4367
		LShiftKey = 160,
		// Token: 0x04001110 RID: 4368
		RShiftKey = 161,
		// Token: 0x04001111 RID: 4369
		LControlKey = 162,
		// Token: 0x04001112 RID: 4370
		RControlKey = 163,
		// Token: 0x04001113 RID: 4371
		LMenu = 164,
		// Token: 0x04001114 RID: 4372
		RMenu = 165,
		// Token: 0x04001115 RID: 4373
		BrowserBack = 166,
		// Token: 0x04001116 RID: 4374
		BrowserForward = 167,
		// Token: 0x04001117 RID: 4375
		BrowserRefresh = 168,
		// Token: 0x04001118 RID: 4376
		BrowserStop = 169,
		// Token: 0x04001119 RID: 4377
		BrowserSearch = 170,
		// Token: 0x0400111A RID: 4378
		BrowserFavorites = 171,
		// Token: 0x0400111B RID: 4379
		BrowserHome = 172,
		// Token: 0x0400111C RID: 4380
		VolumeMute = 173,
		// Token: 0x0400111D RID: 4381
		VolumeDown = 174,
		// Token: 0x0400111E RID: 4382
		VolumeUp = 175,
		// Token: 0x0400111F RID: 4383
		MediaNextTrack = 176,
		// Token: 0x04001120 RID: 4384
		MediaPreviousTrack = 177,
		// Token: 0x04001121 RID: 4385
		MediaStop = 178,
		// Token: 0x04001122 RID: 4386
		MediaPlayPause = 179,
		// Token: 0x04001123 RID: 4387
		LaunchMail = 180,
		// Token: 0x04001124 RID: 4388
		SelectMedia = 181,
		// Token: 0x04001125 RID: 4389
		LaunchApplication1 = 182,
		// Token: 0x04001126 RID: 4390
		LaunchApplication2 = 183,
		// Token: 0x04001127 RID: 4391
		OemSemicolon = 186,
		// Token: 0x04001128 RID: 4392
		Oem1 = 186,
		// Token: 0x04001129 RID: 4393
		Oemplus = 187,
		// Token: 0x0400112A RID: 4394
		Oemcomma = 188,
		// Token: 0x0400112B RID: 4395
		OemMinus = 189,
		// Token: 0x0400112C RID: 4396
		OemPeriod = 190,
		// Token: 0x0400112D RID: 4397
		OemQuestion = 191,
		// Token: 0x0400112E RID: 4398
		Oem2 = 191,
		// Token: 0x0400112F RID: 4399
		Oemtilde = 192,
		// Token: 0x04001130 RID: 4400
		Oem3 = 192,
		// Token: 0x04001131 RID: 4401
		OemOpenBrackets = 219,
		// Token: 0x04001132 RID: 4402
		Oem4 = 219,
		// Token: 0x04001133 RID: 4403
		OemPipe = 220,
		// Token: 0x04001134 RID: 4404
		Oem5 = 220,
		// Token: 0x04001135 RID: 4405
		OemCloseBrackets = 221,
		// Token: 0x04001136 RID: 4406
		Oem6 = 221,
		// Token: 0x04001137 RID: 4407
		OemQuotes = 222,
		// Token: 0x04001138 RID: 4408
		Oem7 = 222,
		// Token: 0x04001139 RID: 4409
		Oem8 = 223,
		// Token: 0x0400113A RID: 4410
		OemBackslash = 226,
		// Token: 0x0400113B RID: 4411
		Oem102 = 226,
		// Token: 0x0400113C RID: 4412
		ProcessKey = 229,
		// Token: 0x0400113D RID: 4413
		Packet = 231,
		// Token: 0x0400113E RID: 4414
		Attn = 246,
		// Token: 0x0400113F RID: 4415
		Crsel = 247,
		// Token: 0x04001140 RID: 4416
		Exsel = 248,
		// Token: 0x04001141 RID: 4417
		EraseEof = 249,
		// Token: 0x04001142 RID: 4418
		Play = 250,
		// Token: 0x04001143 RID: 4419
		Zoom = 251,
		// Token: 0x04001144 RID: 4420
		NoName = 252,
		// Token: 0x04001145 RID: 4421
		Pa1 = 253,
		// Token: 0x04001146 RID: 4422
		OemClear = 254,
		// Token: 0x04001147 RID: 4423
		Shift = 65536,
		// Token: 0x04001148 RID: 4424
		Control = 131072,
		// Token: 0x04001149 RID: 4425
		Alt = 262144
	}
}
