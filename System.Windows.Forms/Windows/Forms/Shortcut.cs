using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x02000358 RID: 856
	[ComVisible(true)]
	public enum Shortcut
	{
		// Token: 0x040020CC RID: 8396
		None,
		// Token: 0x040020CD RID: 8397
		CtrlA = 131137,
		// Token: 0x040020CE RID: 8398
		CtrlB,
		// Token: 0x040020CF RID: 8399
		CtrlC,
		// Token: 0x040020D0 RID: 8400
		CtrlD,
		// Token: 0x040020D1 RID: 8401
		CtrlE,
		// Token: 0x040020D2 RID: 8402
		CtrlF,
		// Token: 0x040020D3 RID: 8403
		CtrlG,
		// Token: 0x040020D4 RID: 8404
		CtrlH,
		// Token: 0x040020D5 RID: 8405
		CtrlI,
		// Token: 0x040020D6 RID: 8406
		CtrlJ,
		// Token: 0x040020D7 RID: 8407
		CtrlK,
		// Token: 0x040020D8 RID: 8408
		CtrlL,
		// Token: 0x040020D9 RID: 8409
		CtrlM,
		// Token: 0x040020DA RID: 8410
		CtrlN,
		// Token: 0x040020DB RID: 8411
		CtrlO,
		// Token: 0x040020DC RID: 8412
		CtrlP,
		// Token: 0x040020DD RID: 8413
		CtrlQ,
		// Token: 0x040020DE RID: 8414
		CtrlR,
		// Token: 0x040020DF RID: 8415
		CtrlS,
		// Token: 0x040020E0 RID: 8416
		CtrlT,
		// Token: 0x040020E1 RID: 8417
		CtrlU,
		// Token: 0x040020E2 RID: 8418
		CtrlV,
		// Token: 0x040020E3 RID: 8419
		CtrlW,
		// Token: 0x040020E4 RID: 8420
		CtrlX,
		// Token: 0x040020E5 RID: 8421
		CtrlY,
		// Token: 0x040020E6 RID: 8422
		CtrlZ,
		// Token: 0x040020E7 RID: 8423
		CtrlShiftA = 196673,
		// Token: 0x040020E8 RID: 8424
		CtrlShiftB,
		// Token: 0x040020E9 RID: 8425
		CtrlShiftC,
		// Token: 0x040020EA RID: 8426
		CtrlShiftD,
		// Token: 0x040020EB RID: 8427
		CtrlShiftE,
		// Token: 0x040020EC RID: 8428
		CtrlShiftF,
		// Token: 0x040020ED RID: 8429
		CtrlShiftG,
		// Token: 0x040020EE RID: 8430
		CtrlShiftH,
		// Token: 0x040020EF RID: 8431
		CtrlShiftI,
		// Token: 0x040020F0 RID: 8432
		CtrlShiftJ,
		// Token: 0x040020F1 RID: 8433
		CtrlShiftK,
		// Token: 0x040020F2 RID: 8434
		CtrlShiftL,
		// Token: 0x040020F3 RID: 8435
		CtrlShiftM,
		// Token: 0x040020F4 RID: 8436
		CtrlShiftN,
		// Token: 0x040020F5 RID: 8437
		CtrlShiftO,
		// Token: 0x040020F6 RID: 8438
		CtrlShiftP,
		// Token: 0x040020F7 RID: 8439
		CtrlShiftQ,
		// Token: 0x040020F8 RID: 8440
		CtrlShiftR,
		// Token: 0x040020F9 RID: 8441
		CtrlShiftS,
		// Token: 0x040020FA RID: 8442
		CtrlShiftT,
		// Token: 0x040020FB RID: 8443
		CtrlShiftU,
		// Token: 0x040020FC RID: 8444
		CtrlShiftV,
		// Token: 0x040020FD RID: 8445
		CtrlShiftW,
		// Token: 0x040020FE RID: 8446
		CtrlShiftX,
		// Token: 0x040020FF RID: 8447
		CtrlShiftY,
		// Token: 0x04002100 RID: 8448
		CtrlShiftZ,
		// Token: 0x04002101 RID: 8449
		F1 = 112,
		// Token: 0x04002102 RID: 8450
		F2,
		// Token: 0x04002103 RID: 8451
		F3,
		// Token: 0x04002104 RID: 8452
		F4,
		// Token: 0x04002105 RID: 8453
		F5,
		// Token: 0x04002106 RID: 8454
		F6,
		// Token: 0x04002107 RID: 8455
		F7,
		// Token: 0x04002108 RID: 8456
		F8,
		// Token: 0x04002109 RID: 8457
		F9,
		// Token: 0x0400210A RID: 8458
		F10,
		// Token: 0x0400210B RID: 8459
		F11,
		// Token: 0x0400210C RID: 8460
		F12,
		// Token: 0x0400210D RID: 8461
		ShiftF1 = 65648,
		// Token: 0x0400210E RID: 8462
		ShiftF2,
		// Token: 0x0400210F RID: 8463
		ShiftF3,
		// Token: 0x04002110 RID: 8464
		ShiftF4,
		// Token: 0x04002111 RID: 8465
		ShiftF5,
		// Token: 0x04002112 RID: 8466
		ShiftF6,
		// Token: 0x04002113 RID: 8467
		ShiftF7,
		// Token: 0x04002114 RID: 8468
		ShiftF8,
		// Token: 0x04002115 RID: 8469
		ShiftF9,
		// Token: 0x04002116 RID: 8470
		ShiftF10,
		// Token: 0x04002117 RID: 8471
		ShiftF11,
		// Token: 0x04002118 RID: 8472
		ShiftF12,
		// Token: 0x04002119 RID: 8473
		CtrlF1 = 131184,
		// Token: 0x0400211A RID: 8474
		CtrlF2,
		// Token: 0x0400211B RID: 8475
		CtrlF3,
		// Token: 0x0400211C RID: 8476
		CtrlF4,
		// Token: 0x0400211D RID: 8477
		CtrlF5,
		// Token: 0x0400211E RID: 8478
		CtrlF6,
		// Token: 0x0400211F RID: 8479
		CtrlF7,
		// Token: 0x04002120 RID: 8480
		CtrlF8,
		// Token: 0x04002121 RID: 8481
		CtrlF9,
		// Token: 0x04002122 RID: 8482
		CtrlF10,
		// Token: 0x04002123 RID: 8483
		CtrlF11,
		// Token: 0x04002124 RID: 8484
		CtrlF12,
		// Token: 0x04002125 RID: 8485
		CtrlShiftF1 = 196720,
		// Token: 0x04002126 RID: 8486
		CtrlShiftF2,
		// Token: 0x04002127 RID: 8487
		CtrlShiftF3,
		// Token: 0x04002128 RID: 8488
		CtrlShiftF4,
		// Token: 0x04002129 RID: 8489
		CtrlShiftF5,
		// Token: 0x0400212A RID: 8490
		CtrlShiftF6,
		// Token: 0x0400212B RID: 8491
		CtrlShiftF7,
		// Token: 0x0400212C RID: 8492
		CtrlShiftF8,
		// Token: 0x0400212D RID: 8493
		CtrlShiftF9,
		// Token: 0x0400212E RID: 8494
		CtrlShiftF10,
		// Token: 0x0400212F RID: 8495
		CtrlShiftF11,
		// Token: 0x04002130 RID: 8496
		CtrlShiftF12,
		// Token: 0x04002131 RID: 8497
		Ins = 45,
		// Token: 0x04002132 RID: 8498
		CtrlIns = 131117,
		// Token: 0x04002133 RID: 8499
		ShiftIns = 65581,
		// Token: 0x04002134 RID: 8500
		Del = 46,
		// Token: 0x04002135 RID: 8501
		CtrlDel = 131118,
		// Token: 0x04002136 RID: 8502
		ShiftDel = 65582,
		// Token: 0x04002137 RID: 8503
		AltRightArrow = 262183,
		// Token: 0x04002138 RID: 8504
		AltLeftArrow = 262181,
		// Token: 0x04002139 RID: 8505
		AltUpArrow,
		// Token: 0x0400213A RID: 8506
		AltDownArrow = 262184,
		// Token: 0x0400213B RID: 8507
		AltBksp = 262152,
		// Token: 0x0400213C RID: 8508
		AltF1 = 262256,
		// Token: 0x0400213D RID: 8509
		AltF2,
		// Token: 0x0400213E RID: 8510
		AltF3,
		// Token: 0x0400213F RID: 8511
		AltF4,
		// Token: 0x04002140 RID: 8512
		AltF5,
		// Token: 0x04002141 RID: 8513
		AltF6,
		// Token: 0x04002142 RID: 8514
		AltF7,
		// Token: 0x04002143 RID: 8515
		AltF8,
		// Token: 0x04002144 RID: 8516
		AltF9,
		// Token: 0x04002145 RID: 8517
		AltF10,
		// Token: 0x04002146 RID: 8518
		AltF11,
		// Token: 0x04002147 RID: 8519
		AltF12,
		// Token: 0x04002148 RID: 8520
		Alt0 = 262192,
		// Token: 0x04002149 RID: 8521
		Alt1,
		// Token: 0x0400214A RID: 8522
		Alt2,
		// Token: 0x0400214B RID: 8523
		Alt3,
		// Token: 0x0400214C RID: 8524
		Alt4,
		// Token: 0x0400214D RID: 8525
		Alt5,
		// Token: 0x0400214E RID: 8526
		Alt6,
		// Token: 0x0400214F RID: 8527
		Alt7,
		// Token: 0x04002150 RID: 8528
		Alt8,
		// Token: 0x04002151 RID: 8529
		Alt9,
		// Token: 0x04002152 RID: 8530
		Ctrl0 = 131120,
		// Token: 0x04002153 RID: 8531
		Ctrl1,
		// Token: 0x04002154 RID: 8532
		Ctrl2,
		// Token: 0x04002155 RID: 8533
		Ctrl3,
		// Token: 0x04002156 RID: 8534
		Ctrl4,
		// Token: 0x04002157 RID: 8535
		Ctrl5,
		// Token: 0x04002158 RID: 8536
		Ctrl6,
		// Token: 0x04002159 RID: 8537
		Ctrl7,
		// Token: 0x0400215A RID: 8538
		Ctrl8,
		// Token: 0x0400215B RID: 8539
		Ctrl9,
		// Token: 0x0400215C RID: 8540
		CtrlShift0 = 196656,
		// Token: 0x0400215D RID: 8541
		CtrlShift1,
		// Token: 0x0400215E RID: 8542
		CtrlShift2,
		// Token: 0x0400215F RID: 8543
		CtrlShift3,
		// Token: 0x04002160 RID: 8544
		CtrlShift4,
		// Token: 0x04002161 RID: 8545
		CtrlShift5,
		// Token: 0x04002162 RID: 8546
		CtrlShift6,
		// Token: 0x04002163 RID: 8547
		CtrlShift7,
		// Token: 0x04002164 RID: 8548
		CtrlShift8,
		// Token: 0x04002165 RID: 8549
		CtrlShift9
	}
}
