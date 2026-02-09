using System;

namespace System.Data.SqlClient
{
	// Token: 0x02000237 RID: 567
	internal class ColumnEncryptionKeyInfo
	{
		// Token: 0x06002322 RID: 8994 RVA: 0x000F41EC File Offset: 0x000F35EC
		internal ColumnEncryptionKeyInfo(byte[] decryptedKey, int databaseId, byte[] keyMetadataVersion, int keyid)
		{
			if (decryptedKey == null)
			{
				throw SQL.NullArgumentInConstructorInternal(ColumnEncryptionKeyInfo._decryptedKeyName, ColumnEncryptionKeyInfo._className);
			}
			if (decryptedKey.Length == 0)
			{
				throw SQL.EmptyArgumentInConstructorInternal(ColumnEncryptionKeyInfo._decryptedKeyName, ColumnEncryptionKeyInfo._className);
			}
			if (keyMetadataVersion == null)
			{
				throw SQL.NullArgumentInConstructorInternal(ColumnEncryptionKeyInfo._keyMetadataVersionName, ColumnEncryptionKeyInfo._className);
			}
			if (keyMetadataVersion.Length == 0)
			{
				throw SQL.EmptyArgumentInConstructorInternal(ColumnEncryptionKeyInfo._keyMetadataVersionName, ColumnEncryptionKeyInfo._className);
			}
			this.KeyId = keyid;
			this.DatabaseId = databaseId;
			this.DecryptedKeyBytes = decryptedKey;
			this.KeyMetadataVersionBytes = keyMetadataVersion;
			ushort value;
			try
			{
				value = (ushort)keyid;
			}
			catch (Exception innerException)
			{
				throw SQL.InvalidKeyIdUnableToCastToUnsignedShort(keyid, innerException);
			}
			this.KeyIdBytes = BitConverter.GetBytes(value);
			try
			{
			}
			catch (Exception innerException2)
			{
				throw SQL.InvalidDatabaseIdUnableToCastToUnsignedInt(databaseId, innerException2);
			}
			this.DatabaseIdBytes = BitConverter.GetBytes((uint)databaseId);
		}

		// Token: 0x06002323 RID: 8995 RVA: 0x000F42D8 File Offset: 0x000F36D8
		internal int GetLengthForSerialization()
		{
			int num = 0;
			num += this.DecryptedKeyBytes.Length;
			num += this.KeyIdBytes.Length;
			num += this.DatabaseIdBytes.Length;
			return num + this.KeyMetadataVersionBytes.Length;
		}

		// Token: 0x06002324 RID: 8996 RVA: 0x000F4314 File Offset: 0x000F3714
		internal int SerializeToBuffer(byte[] bytePackage, int startOffset)
		{
			if (bytePackage == null)
			{
				throw SQL.NullArgumentInternal(ColumnEncryptionKeyInfo._bytePackageName, ColumnEncryptionKeyInfo._className, ColumnEncryptionKeyInfo._serializeToBufferMethodName);
			}
			if (bytePackage.Length == 0)
			{
				throw SQL.EmptyArgumentInternal(ColumnEncryptionKeyInfo._bytePackageName, ColumnEncryptionKeyInfo._className, ColumnEncryptionKeyInfo._serializeToBufferMethodName);
			}
			if (startOffset >= bytePackage.Length)
			{
				throw SQL.OffsetOutOfBounds(ColumnEncryptionKeyInfo._startOffsetName, ColumnEncryptionKeyInfo._className, ColumnEncryptionKeyInfo._serializeToBufferMethodName);
			}
			if (bytePackage.Length - startOffset < this.GetLengthForSerialization())
			{
				throw SQL.InsufficientBuffer(ColumnEncryptionKeyInfo._bytePackageName, ColumnEncryptionKeyInfo._className, ColumnEncryptionKeyInfo._serializeToBufferMethodName);
			}
			Buffer.BlockCopy(this.DatabaseIdBytes, 0, bytePackage, startOffset, this.DatabaseIdBytes.Length);
			startOffset += this.DatabaseIdBytes.Length;
			Buffer.BlockCopy(this.KeyMetadataVersionBytes, 0, bytePackage, startOffset, this.KeyMetadataVersionBytes.Length);
			startOffset += this.KeyMetadataVersionBytes.Length;
			Buffer.BlockCopy(this.KeyIdBytes, 0, bytePackage, startOffset, this.KeyIdBytes.Length);
			startOffset += this.KeyIdBytes.Length;
			Buffer.BlockCopy(this.DecryptedKeyBytes, 0, bytePackage, startOffset, this.DecryptedKeyBytes.Length);
			startOffset += this.DecryptedKeyBytes.Length;
			return startOffset;
		}

		// Token: 0x04001538 RID: 5432
		internal readonly int KeyId;

		// Token: 0x04001539 RID: 5433
		internal readonly int DatabaseId;

		// Token: 0x0400153A RID: 5434
		internal readonly byte[] DecryptedKeyBytes;

		// Token: 0x0400153B RID: 5435
		internal readonly byte[] KeyIdBytes;

		// Token: 0x0400153C RID: 5436
		internal readonly byte[] DatabaseIdBytes;

		// Token: 0x0400153D RID: 5437
		internal readonly byte[] KeyMetadataVersionBytes;

		// Token: 0x0400153E RID: 5438
		private static readonly string _decryptedKeyName = "DecryptedKey";

		// Token: 0x0400153F RID: 5439
		private static readonly string _keyMetadataVersionName = "KeyMetadataVersion";

		// Token: 0x04001540 RID: 5440
		private static readonly string _className = "ColumnEncryptionKeyInfo";

		// Token: 0x04001541 RID: 5441
		private static readonly string _bytePackageName = "BytePackage";

		// Token: 0x04001542 RID: 5442
		private static readonly string _serializeToBufferMethodName = "SerializeToBuffer";

		// Token: 0x04001543 RID: 5443
		private static readonly string _startOffsetName = "StartOffset";
	}
}
