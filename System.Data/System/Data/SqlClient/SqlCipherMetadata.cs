using System;

namespace System.Data.SqlClient
{
	// Token: 0x02000222 RID: 546
	internal class SqlCipherMetadata
	{
		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06002220 RID: 8736 RVA: 0x000EE0D4 File Offset: 0x000ED4D4
		// (set) Token: 0x06002221 RID: 8737 RVA: 0x000EE0E8 File Offset: 0x000ED4E8
		internal SqlTceCipherInfoEntry? EncryptionInfo
		{
			get
			{
				return this._sqlTceCipherInfoEntry;
			}
			set
			{
				this._sqlTceCipherInfoEntry = value;
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06002222 RID: 8738 RVA: 0x000EE0FC File Offset: 0x000ED4FC
		internal byte CipherAlgorithmId
		{
			get
			{
				return this._cipherAlgorithmId;
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06002223 RID: 8739 RVA: 0x000EE110 File Offset: 0x000ED510
		internal string CipherAlgorithmName
		{
			get
			{
				return this._cipherAlgorithmName;
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06002224 RID: 8740 RVA: 0x000EE124 File Offset: 0x000ED524
		internal byte EncryptionType
		{
			get
			{
				return this._encryptionType;
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06002225 RID: 8741 RVA: 0x000EE138 File Offset: 0x000ED538
		internal byte NormalizationRuleVersion
		{
			get
			{
				return this._normalizationRuleVersion;
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06002226 RID: 8742 RVA: 0x000EE14C File Offset: 0x000ED54C
		// (set) Token: 0x06002227 RID: 8743 RVA: 0x000EE160 File Offset: 0x000ED560
		internal SqlClientEncryptionAlgorithm CipherAlgorithm
		{
			get
			{
				return this._sqlClientEncryptionAlgorithm;
			}
			set
			{
				this._sqlClientEncryptionAlgorithm = value;
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06002228 RID: 8744 RVA: 0x000EE174 File Offset: 0x000ED574
		// (set) Token: 0x06002229 RID: 8745 RVA: 0x000EE188 File Offset: 0x000ED588
		internal SqlEncryptionKeyInfo? EncryptionKeyInfo
		{
			get
			{
				return this._sqlEncryptionKeyInfo;
			}
			set
			{
				this._sqlEncryptionKeyInfo = value;
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x0600222A RID: 8746 RVA: 0x000EE19C File Offset: 0x000ED59C
		internal ushort CekTableOrdinal
		{
			get
			{
				return this._ordinal;
			}
		}

		// Token: 0x0600222B RID: 8747 RVA: 0x000EE1B0 File Offset: 0x000ED5B0
		internal SqlCipherMetadata(SqlTceCipherInfoEntry? sqlTceCipherInfoEntry, ushort ordinal, byte cipherAlgorithmId, string cipherAlgorithmName, byte encryptionType, byte normalizationRuleVersion)
		{
			this._sqlTceCipherInfoEntry = sqlTceCipherInfoEntry;
			this._ordinal = ordinal;
			this._cipherAlgorithmId = cipherAlgorithmId;
			this._cipherAlgorithmName = cipherAlgorithmName;
			this._encryptionType = encryptionType;
			this._normalizationRuleVersion = normalizationRuleVersion;
			this._sqlEncryptionKeyInfo = null;
		}

		// Token: 0x0600222C RID: 8748 RVA: 0x000EE1FC File Offset: 0x000ED5FC
		internal bool IsAlgorithmInitialized()
		{
			return this._sqlClientEncryptionAlgorithm != null;
		}

		// Token: 0x04001471 RID: 5233
		private SqlTceCipherInfoEntry? _sqlTceCipherInfoEntry;

		// Token: 0x04001472 RID: 5234
		private readonly byte _cipherAlgorithmId;

		// Token: 0x04001473 RID: 5235
		private readonly string _cipherAlgorithmName;

		// Token: 0x04001474 RID: 5236
		private readonly byte _encryptionType;

		// Token: 0x04001475 RID: 5237
		private readonly byte _normalizationRuleVersion;

		// Token: 0x04001476 RID: 5238
		private SqlClientEncryptionAlgorithm _sqlClientEncryptionAlgorithm;

		// Token: 0x04001477 RID: 5239
		private SqlEncryptionKeyInfo? _sqlEncryptionKeyInfo;

		// Token: 0x04001478 RID: 5240
		private readonly ushort _ordinal;
	}
}
