using System;

namespace NPOI.DDF
{
	// Token: 0x020000A8 RID: 168
	public abstract class EscherProperty
	{
		// Token: 0x0600052B RID: 1323 RVA: 0x0000D20E File Offset: 0x0000B40E
		public EscherProperty(short id)
		{
			this.id = id;
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0000D21D File Offset: 0x0000B41D
		public EscherProperty(short propertyNumber, bool isComplex, bool isBlipId)
		{
			this.id = (short)((int)propertyNumber + (isComplex ? 32768 : 0) + (isBlipId ? 16384 : 0));
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x0000D245 File Offset: 0x0000B445
		public virtual short Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x0000D24D File Offset: 0x0000B44D
		public virtual short PropertyNumber
		{
			get
			{
				return this.id & 16383;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x0000D25C File Offset: 0x0000B45C
		public virtual bool IsComplex
		{
			get
			{
				return (this.id & short.MinValue) != 0;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x0000D270 File Offset: 0x0000B470
		public virtual bool IsBlipId
		{
			get
			{
				return (this.id & 16384) != 0;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x0000D284 File Offset: 0x0000B484
		public virtual string Name
		{
			get
			{
				return EscherProperties.GetPropertyName(this.id);
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x0000D291 File Offset: 0x0000B491
		public virtual int PropertySize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x06000533 RID: 1331
		public abstract int SerializeSimplePart(byte[] data, int pos);

		// Token: 0x06000534 RID: 1332
		public abstract int SerializeComplexPart(byte[] data, int pos);

		// Token: 0x0400025A RID: 602
		protected short id;
	}
}
