using System;

namespace System.Net
{
	// Token: 0x02000212 RID: 530
	[Flags]
	internal enum Alg
	{
		// Token: 0x0400157E RID: 5502
		Any = 0,
		// Token: 0x0400157F RID: 5503
		ClassSignture = 8192,
		// Token: 0x04001580 RID: 5504
		ClassEncrypt = 24576,
		// Token: 0x04001581 RID: 5505
		ClassHash = 32768,
		// Token: 0x04001582 RID: 5506
		ClassKeyXch = 40960,
		// Token: 0x04001583 RID: 5507
		TypeRSA = 1024,
		// Token: 0x04001584 RID: 5508
		TypeBlock = 1536,
		// Token: 0x04001585 RID: 5509
		TypeStream = 2048,
		// Token: 0x04001586 RID: 5510
		TypeDH = 2560,
		// Token: 0x04001587 RID: 5511
		NameDES = 1,
		// Token: 0x04001588 RID: 5512
		NameRC2 = 2,
		// Token: 0x04001589 RID: 5513
		Name3DES = 3,
		// Token: 0x0400158A RID: 5514
		NameAES_128 = 14,
		// Token: 0x0400158B RID: 5515
		NameAES_192 = 15,
		// Token: 0x0400158C RID: 5516
		NameAES_256 = 16,
		// Token: 0x0400158D RID: 5517
		NameAES = 17,
		// Token: 0x0400158E RID: 5518
		NameRC4 = 1,
		// Token: 0x0400158F RID: 5519
		NameMD5 = 3,
		// Token: 0x04001590 RID: 5520
		NameSHA = 4,
		// Token: 0x04001591 RID: 5521
		NameSHA256 = 12,
		// Token: 0x04001592 RID: 5522
		NameSHA384 = 13,
		// Token: 0x04001593 RID: 5523
		NameSHA512 = 14,
		// Token: 0x04001594 RID: 5524
		NameDH_Ephem = 2
	}
}
