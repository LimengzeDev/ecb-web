using System;
using System.Collections.Generic;

namespace System.Data.SqlClient
{
	// Token: 0x02000216 RID: 534
	internal struct SqlTceCipherInfoEntry
	{
		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x060021ED RID: 8685 RVA: 0x000ED514 File Offset: 0x000EC914
		internal int Ordinal
		{
			get
			{
				return this._ordinal;
			}
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x060021EE RID: 8686 RVA: 0x000ED528 File Offset: 0x000EC928
		internal int DatabaseId
		{
			get
			{
				return this._databaseId;
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x060021EF RID: 8687 RVA: 0x000ED53C File Offset: 0x000EC93C
		internal int CekId
		{
			get
			{
				return this._cekId;
			}
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x060021F0 RID: 8688 RVA: 0x000ED550 File Offset: 0x000EC950
		internal int CekVersion
		{
			get
			{
				return this._cekVersion;
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x060021F1 RID: 8689 RVA: 0x000ED564 File Offset: 0x000EC964
		internal byte[] CekMdVersion
		{
			get
			{
				return this._cekMdVersion;
			}
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x060021F2 RID: 8690 RVA: 0x000ED578 File Offset: 0x000EC978
		internal List<SqlEncryptionKeyInfo> ColumnEncryptionKeyValues
		{
			get
			{
				return this._columnEncryptionKeyValues;
			}
		}

		// Token: 0x060021F3 RID: 8691 RVA: 0x000ED58C File Offset: 0x000EC98C
		internal void Add(byte[] encryptedKey, int databaseId, int cekId, int cekVersion, byte[] cekMdVersion, string keyPath, string keyStoreName, string algorithmName)
		{
			SqlEncryptionKeyInfo item = default(SqlEncryptionKeyInfo);
			item.encryptedKey = encryptedKey;
			item.databaseId = databaseId;
			item.cekId = cekId;
			item.cekVersion = cekVersion;
			item.cekMdVersion = cekMdVersion;
			item.keyPath = keyPath;
			item.keyStoreName = keyStoreName;
			item.algorithmName = algorithmName;
			this._columnEncryptionKeyValues.Add(item);
			if (this._databaseId == 0)
			{
				this._databaseId = databaseId;
				this._cekId = cekId;
				this._cekVersion = cekVersion;
				this._cekMdVersion = cekMdVersion;
			}
		}

		// Token: 0x060021F4 RID: 8692 RVA: 0x000ED618 File Offset: 0x000ECA18
		internal SqlTceCipherInfoEntry(int ordinal = 0)
		{
			this = default(SqlTceCipherInfoEntry);
			this._ordinal = ordinal;
			this._databaseId = 0;
			this._cekId = 0;
			this._cekVersion = 0;
			this._cekMdVersion = null;
			this._columnEncryptionKeyValues = new List<SqlEncryptionKeyInfo>();
		}

		// Token: 0x0400141C RID: 5148
		private readonly List<SqlEncryptionKeyInfo> _columnEncryptionKeyValues;

		// Token: 0x0400141D RID: 5149
		private readonly int _ordinal;

		// Token: 0x0400141E RID: 5150
		private int _databaseId;

		// Token: 0x0400141F RID: 5151
		private int _cekId;

		// Token: 0x04001420 RID: 5152
		private int _cekVersion;

		// Token: 0x04001421 RID: 5153
		private byte[] _cekMdVersion;
	}
}
